// Companion to Orca QA: native Chrome profile settings for JavaScript off and actual browser zoom.
// Connect only to the disposable Chrome instance started on port 9237, never a user's browser.
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';

const [directory, profile, mode = 'nojs'] = process.argv.slice(2);
if (!directory || !profile || !['nojs', 'zoom'].includes(mode)) throw new Error('directory, disposable profile, and mode required');
mkdirSync(directory, { recursive: true });
const targets = await (await fetch('http://127.0.0.1:9237/json/list')).json();
const target = targets.find(item => item.type === 'page' && item.url.startsWith('http://127.0.0.1:5097/'));
if (!target) throw new Error('Dedicated synthetic page not found');
const socket = new WebSocket(target.webSocketDebuggerUrl);
await new Promise((resolve, reject) => { socket.onopen = resolve; socket.onerror = reject; });
let nextId = 0;
const pending = new Map();
socket.onmessage = event => {
    const message = JSON.parse(event.data);
    const resolve = pending.get(message.id);
    if (resolve) { pending.delete(message.id); resolve(message); }
};
const send = async (method, params = {}) => {
    const id = ++nextId;
    const reply = new Promise(resolve => pending.set(id, resolve));
    socket.send(JSON.stringify({ id, method, params }));
    const message = await reply;
    if (message.error) throw new Error(JSON.stringify(message.error));
    return message.result;
};
const evaluate = async expression => {
    const reply = await send('Runtime.evaluate', { expression, returnByValue: true, awaitPromise: true });
    if (reply.exceptionDetails) throw new Error(JSON.stringify(reply.exceptionDetails));
    return reply.result.value;
};
const wait = async expression => {
    const deadline = Date.now() + 10000;
    while (!await evaluate(expression)) {
        if (Date.now() > deadline) throw new Error('Timed out: ' + expression);
        await new Promise(resolve => setTimeout(resolve, 100));
    }
};
const fill = async (selector, value) => {
    await evaluate(`document.querySelector(${JSON.stringify(selector)}).focus()`);
    await send('Input.dispatchKeyEvent', { type: 'keyDown', key: 'a', code: 'KeyA', modifiers: 2, windowsVirtualKeyCode: 65 });
    await send('Input.dispatchKeyEvent', { type: 'keyUp', key: 'a', code: 'KeyA', modifiers: 2, windowsVirtualKeyCode: 65 });
    await send('Input.insertText', { text: String(value) });
};
const click = async selector => {
    const point = await evaluate(`(()=>{const e=document.querySelector(${JSON.stringify(selector)});e.scrollIntoView({block:'center'});const r=e.getBoundingClientRect();return {x:r.x+r.width/2,y:r.y+r.height/2};})()`);
    await send('Input.dispatchMouseEvent', { type: 'mousePressed', button: 'left', clickCount: 1, ...point });
    await send('Input.dispatchMouseEvent', { type: 'mouseReleased', button: 'left', clickCount: 1, ...point });
};
const result = { timestamp: new Date().toISOString(), mode, checks: [], passed: false };
const assert = (value, label) => { if (!value) throw new Error(label); result.checks.push(label); console.log('PASS ' + label); };
const picture = async name => {
    const image = await send('Page.captureScreenshot', { format: 'png', captureBeyondViewport: false });
    writeFileSync(join(directory, name + '.png'), Buffer.from(image.data, 'base64'));
};
try {
    await send('Page.enable');
    result.browser = await send('Browser.getVersion');
    result.window = await send('Browser.getWindowForTarget', { targetId: target.id });
    // Set the native Chrome setting through its own settings API, not emulation/CSS.
    const settingsPage = await (await fetch('http://127.0.0.1:9237/json/new?chrome://settings/appearance', { method: 'PUT' })).json();
    const settingsSocket = new WebSocket(settingsPage.webSocketDebuggerUrl);
    await new Promise(resolve => settingsSocket.onopen = resolve);
    const zoomReply = new Promise(resolve => settingsSocket.onmessage = event => {
        const message = JSON.parse(event.data); if (message.id === 1) resolve(message);
    });
    settingsSocket.send(JSON.stringify({ id: 1, method: 'Runtime.evaluate', params: {
        expression: 'new Promise(resolve=>chrome.settingsPrivate.setDefaultZoom(2,()=>chrome.settingsPrivate.getDefaultZoom(resolve)))',
        awaitPromise: true, returnByValue: true
    } }));
    result.nativeZoom = (await zoomReply).result?.result?.value;
    settingsSocket.close();
    await fetch('http://127.0.0.1:9237/json/close/' + settingsPage.id);
    await wait(`innerWidth <= ${result.window.bounds.width / 2}`);
    const settings = JSON.parse(readFileSync(join(profile, 'Default', 'Preferences'), 'utf8'));
    result.settings = { javascript: settings.profile?.default_content_setting_values?.javascript, zoomLevel: settings.partition?.default_zoom_level };
    result.metrics = await evaluate(`({width:innerWidth,height:innerHeight,dpr:devicePixelRatio,visualScale:visualViewport.scale,
        cssZoom:getComputedStyle(document.documentElement).zoom,marker:!!document.querySelector('[name=AmountFormat]'),
        optionsHidden:document.querySelector('[data-month-options]').hidden,
        fallbackVisible:!!document.querySelector('[data-month-fallback]').getClientRects().length,
        noscriptVisible:!!document.querySelector('noscript p')?.getClientRects().length})`);
    assert(result.nativeZoom === 2, 'Chrome settings API reports native zoom 200%');
    assert(result.metrics.width <= result.window.bounds.width / 2 && result.metrics.cssZoom === '1' && result.metrics.visualScale === 1, '200% uses browser zoom rather than CSS zoom or pinch emulation');
    if (mode === 'nojs') {
        assert(result.settings.javascript === 2 && !result.metrics.marker && result.metrics.optionsHidden && result.metrics.fallbackVisible && result.metrics.noscriptVisible, 'JavaScript is actually disabled by Chrome setting; native fallback and noscript visible');
        await fill('#ProfileName', 'QA no-JS — native 200%'); await fill('#Gross', '30000000,50');
        await click('[data-preview-submit]');
        await wait('location.search.includes("handler=Preview") && !!document.querySelector(".monthly-preview")');
        assert(await evaluate('document.getElementById("Gross").value === "30000000,50" && document.querySelectorAll(".monthly-preview tbody tr").length === 12'), 'Native no-JS POST previews twelve months with decimal comma');
        await picture('native-nojs-preview-200');
        await evaluate('document.getElementById("SelectedMonth").value="12"');
        await click('[data-month-fallback] button');
        await wait('!!document.getElementById("Exceptions_11__Insurance") && document.getElementById("Exceptions_11__Insurance").type !== "hidden"');
        await fill('#Exceptions_11__Insurance', '1234,50');
        await click('button[formaction*="handler=Save"]');
        await wait('!!document.getElementById("ProfileId")?.value && location.search.includes("id=")');
        assert(await evaluate('document.getElementById("Exceptions_11__Insurance").value === "1234.50" || document.getElementById("Exceptions_11__Insurance").value === "1234,50"'), 'Native no-JS save preserves month twelve decimal');
        await fill('#Gross', '-1'); await click('button[formaction*="handler=Save"]');
        await wait('!!document.querySelector(".error-summary")');
        assert(await evaluate('document.getElementById("Gross").value === "-1" && document.getElementById("Exceptions_11__Insurance").value.replace(",",".") === "1234.50"'), 'Native no-JS validation preserves attempted value and other month');
        await picture('native-nojs-error-200');
    } else {
        assert(result.metrics.marker && !result.metrics.optionsHidden, 'JavaScript enabled at actual browser zoom 200%');
        await fill('#ProfileName', 'QA focus — native zoom 200%'); await fill('#Gross', '30000000');
        await click('button[formaction*="handler=Save"]');
        await wait('document.querySelector("[data-action-status]").textContent === "Đã lưu hồ sơ."');
        assert(await evaluate('document.activeElement.matches(\'button[formaction*="handler=Save"]\') && document.activeElement.getBoundingClientRect().top >= 0 && document.activeElement.getBoundingClientRect().bottom <= innerHeight'), 'At native zoom 200%, Save retains visible focus');
        await picture('native-zoom200-save-focus');
        await send('Input.dispatchKeyEvent', { type: 'keyDown', key: 'Tab', code: 'Tab', windowsVirtualKeyCode: 9 });
        await send('Input.dispatchKeyEvent', { type: 'keyUp', key: 'Tab', code: 'Tab', windowsVirtualKeyCode: 9 });
        assert(await evaluate('document.activeElement.id !== "FromMonth"'), 'At native zoom 200%, Tab continues after Save');
        assert(await evaluate('document.documentElement.scrollWidth <= innerWidth'), 'No page overflow at native browser zoom 200%');
        await picture('native-zoom200-tab');
    }
    result.passed = true;
} catch (error) { result.error = error.stack; process.exitCode = 1; console.error(error.message); }
finally {
    writeFileSync(join(directory, 'native-' + mode + '.json'), JSON.stringify(result, null, 2) + '\n');
    socket.close();
}
