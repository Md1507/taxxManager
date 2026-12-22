// Targeted follow-up: stale inline feedback plus keyboard continuity after form replacement.
import { spawnSync } from 'node:child_process';
import { copyFileSync, readFileSync, writeFileSync } from 'node:fs';
import { createHash } from 'node:crypto';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
const [orca, worktree, directory] = process.argv.slice(2);
const base = 'http://127.0.0.1:5097';
const result = { timestamp: new Date().toISOString(), checks: [], passed: false };
let page;
const call = (...args) => {
    const run = spawnSync(orca, [...args, '--json'], { cwd: tmpdir(), encoding: 'utf8', timeout: 30000 });
    if (run.error) throw run.error;
    const reply = JSON.parse(run.stdout);
    if (!reply.ok) throw new Error(JSON.stringify(reply.error));
    return reply.result;
};
const cmd = (...args) => call(args[0], '--page', page, ...args.slice(1));
const read = expression => JSON.parse(cmd('eval', '--expression', `JSON.stringify((()=>{${expression}})())`).result);
const assert = (value, label) => { if (!value) throw new Error(label); result.checks.push(label); console.log('PASS ' + label); };
const click = selector => cmd('click', '--selector', selector);
const fill = (selector, value) => cmd('fill', '--selector', selector, '--value', value);
const idle = () => cmd('wait', '--selector', '[data-forecast-form]:not([aria-busy])');
const picture = name => {
    const capture = cmd('screenshot');
    copyFileSync(capture.path || capture.filePath || capture.screenshotPath, join(directory, name + '.png'));
};
try {
    const served = await (await fetch(base + '/workspace.js')).text();
    const hash = text => createHash('sha256').update(text).digest('hex');
    result.sourceHash = hash(readFileSync('src/TaxManager.Web/wwwroot/workspace.js'));
    result.servedHash = hash(served);
    assert(result.sourceHash === result.servedHash, 'Host serves current workspace.js bytes');
    page = call('tab', 'create', '--worktree', worktree, '--url', base + '/Forecast').browserPageId;
    cmd('viewport', '--width', '390', '--height', '844');
    cmd('snapshot', '--interactive');
    fill('#ProfileName', 'QA focus/feedback — synthetic'); fill('#Gross', '30000000');
    click('button[formaction*="handler=Save"]'); idle();
    result.profile = read('return document.getElementById("ProfileId").value;');
    read('window.qaKeys=[];document.addEventListener("keydown",e=>window.qaKeys.push({key:e.key,shift:e.shiftKey,trusted:e.isTrusted}));return true;');
    cmd('keypress', '--key', 'Tab');
    cmd('keypress', '--key', 'Shift+Tab');
    result.focus = read(`const e=document.activeElement,c=getComputedStyle(e),r=e.getBoundingClientRect();return {
        hasFocus:document.hasFocus(),save:e.matches('button[formaction*="handler=Save"]'),visible:e.matches(':focus-visible'),
        outline:c.outline,outlineColor:c.outlineColor,background:getComputedStyle(e.closest('.form-actions')).backgroundColor,
        top:r.top,bottom:r.bottom,height:innerHeight,keys:window.qaKeys};`);
    assert(result.focus.hasFocus && result.focus.save && result.focus.visible && !result.focus.outline.startsWith('0px') && result.focus.top >= 0 && result.focus.bottom <= result.focus.height, 'Tab and Shift+Tab return to visible Save focus');
    assert(result.focus.keys.some(k => k.key === 'Tab' && k.shift && k.trusted), 'Shift+Tab uses trusted keyboard event');
    picture('keyboard-save-focus-390');
    result.actionLayouts = [];
    for (const width of [320, 390, 555, 768, 769, 1440]) {
        cmd('viewport', '--width', String(width), '--height', '844');
        cmd('scrollintoview', '--selector', '.form-actions');
        const layout = read(`const rect=e=>{const r=e.getBoundingClientRect();return {x:r.x,y:r.y,width:r.width,height:r.height,bottom:r.bottom};};
            return {width:innerWidth,overflow:document.documentElement.scrollWidth>innerWidth,
                preview:rect(document.querySelector('[data-preview-submit]')),save:rect(document.querySelector('button[formaction*="handler=Save"]')),
                feedback:rect(document.querySelector('[data-inline-action-status]')),hintVisible:!!document.querySelector('.forecast-preview-hint').getClientRects().length};`);
        result.actionLayouts.push(layout);
        assert(!layout.overflow && layout.hintVisible, 'Action guidance visible without overflow at ' + width);
        if (width <= 768) assert(Math.abs(layout.preview.x-layout.save.x)<1 && Math.abs(layout.preview.width-layout.save.width)<1 && layout.save.y>=layout.preview.bottom && layout.feedback.y>=layout.save.bottom, 'Mobile actions align and feedback follows Save at ' + width);
        if ([320,390,555,1440].includes(width)) picture('actions-aligned-' + width);
    }
    cmd('viewport', '--width', '390', '--height', '844');
    // Viewport changes retain native focus on Save; continue keyboard activation.
    const revision = read('return Number(document.getElementById("Revision").value);');
    cmd('keypress', '--key', 'Space'); idle();
    assert(read('return Number(document.getElementById("Revision").value);') === revision + 1, 'Space activates focused Save exactly once');
    fill('#Gross', '-1'); click('button[formaction*="handler=Save"]'); idle();
    assert(read('return !!document.querySelector("[data-inline-action-status]") && document.activeElement.matches(".error-summary");'), 'Failed validation has inline feedback and focused summary');
    fill('#Gross', '30000000'); click('[data-preview-submit]');
    cmd('wait', '--selector', '[data-preview-submit]:not([aria-disabled])');
    result.previewAfterValidation = read('return {gross:document.getElementById("Gross").value,status:document.querySelector("[data-preview-status]").textContent,errors:document.querySelector("[data-preview-errors]").textContent,global:document.querySelector("[data-action-status]").textContent,inline:document.querySelector("[data-inline-action-status]")?.textContent};');
    assert(read('return !document.querySelector("[data-inline-action-status]") && document.querySelector("[data-action-status]").textContent === "" && !document.querySelector(".error-summary");'), 'Preview clears both stale global and inline validation feedback');
    read('window.qaFetch=fetch;window.fetch=()=>Promise.reject(new Error("QA"));return true;');
    click('button[formaction*="handler=Save"]'); idle();
    assert(read('return document.querySelector("[data-inline-action-status]").textContent.includes("Không nhận được kết quả lưu");'), 'Rejected transport shows uncertain-save feedback');
    read('window.fetch=window.qaFetch;return true;'); click('[data-preview-submit]');
    cmd('wait', '--selector', '[data-preview-submit]:not([aria-disabled])');
    assert(read('return !document.querySelector("[data-inline-action-status]") && document.querySelector("[data-action-status]").textContent === "";'), 'Preview clears stale transport feedback without claiming a save');
    result.metrics = read(`
        const rgb=s=>s.match(/[\\d.]+/g).slice(0,3).map(Number);
        const luminance=s=>rgb(s).map(v=>{v/=255;return v<=.04045?v/12.92:((v+.055)/1.055)**2.4;}).reduce((a,v,i)=>a+v*[.2126,.7152,.0722][i],0);
        const ratio=(a,b)=>{a=luminance(a);b=luminance(b);return (Math.max(a,b)+.05)/(Math.min(a,b)+.05);};
        const save=document.querySelector('button[formaction*="handler=Save"]'),s=getComputedStyle(save);
        const hint=document.querySelector('.forecast-preview-hint'),h=getComputedStyle(hint),b=getComputedStyle(hint.closest('.form-actions'));
        return {browser:navigator.userAgent,save:{foreground:s.color,background:s.backgroundColor,ratio:ratio(s.color,s.backgroundColor)},
            hint:{foreground:h.color,background:b.backgroundColor,ratio:ratio(h.color,b.backgroundColor)},
            focus:{color:${JSON.stringify(result.focus.outlineColor)},background:${JSON.stringify(result.focus.background)},
                ratio:ratio(${JSON.stringify(result.focus.outlineColor)},${JSON.stringify(result.focus.background)})},
            targets:[...document.querySelectorAll('[data-month-options] button')].map(e=>{const r=e.getBoundingClientRect();return {width:r.width,height:r.height};})};`);
    assert(result.metrics.save.ratio >= 4.5 && result.metrics.hint.ratio >= 4.5, 'Save and action guidance meet text contrast 4.5:1');
    assert(result.metrics.focus.ratio >= 3, 'Focus ring meets 3:1 against action surface');
    assert(result.metrics.targets.every(r => r.width >= 24 && r.height >= 24), 'Month controls meet 24px target floor');
    result.passed = true;
} catch (error) { result.error = error.stack; process.exitCode = 1; }
finally {
    if (page) {
        try { cmd('viewport', '--reset'); call('tab', 'close', '--page', page); }
        catch (error) { result.cleanupError = error.message; process.exitCode = 1; }
    }
    writeFileSync(join(directory, 'focus-feedback.json'), JSON.stringify(result, null, 2) + '\n');
    console.log(JSON.stringify(result));
}
