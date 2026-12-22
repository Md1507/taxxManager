// Repeatable QA of real UI behavior; writes only synthetic data on the dedicated QA host.
import { spawnSync } from 'node:child_process';
import { copyFileSync, mkdirSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join, resolve } from 'node:path';

const [orca, base, directory, worktree] = process.argv.slice(2);
if (!orca || base !== 'http://127.0.0.1:5097' || !directory || !worktree) throw new Error('Dedicated QA host 5097 required');
mkdirSync(directory, { recursive: true });
const report = { timestamp: new Date().toISOString(), base, checks: [], images: [], passed: false };
let page;
const call = (...args) => {
    const run = spawnSync(orca, [...args, '--json'], { cwd: tmpdir(), encoding: 'utf8', timeout: 30000 });
    if (run.error) throw run.error;
    const reply = JSON.parse(run.stdout);
    if (!reply.ok) throw new Error(JSON.stringify(reply.error));
    return reply.result;
};
const cmd = (...args) => args[0] === 'set'
    ? call('set', args[1], '--page', page, ...args.slice(2))
    : call(args[0], '--page', page, ...args.slice(1));
const read = expression => JSON.parse(cmd('eval', '--expression', `JSON.stringify((()=>{const value=(0,eval)(${JSON.stringify(expression)});return value===undefined||typeof value==='function'?null:value;})())`).result);
const data = expression => JSON.parse(read(`JSON.stringify(${expression})`));
const assert = (condition, label) => { if (!condition) throw new Error(label); report.checks.push(label); console.log('PASS ' + label); };
const fill = (selector, value) => cmd('fill', '--selector', selector, '--value', String(value));
const click = selector => cmd('click', '--selector', selector);
const field = id => read(`document.getElementById(${JSON.stringify(id)}).value`);
const active = () => read('document.activeElement.id');
const idle = () => cmd('wait', '--selector', '[data-forecast-form]:not([aria-busy])');
const action = handler => { click(`button[formaction*="handler=${handler}"]`); idle(); };
const selectMonth = month => { click(`[data-month-options] button[value="${month}"]`); idle(); };
const save = () => { action('Save'); assert(read('document.activeElement.matches(\'button[formaction*="handler=Save"]\')'), 'Save restores focus'); };
const preview = () => { click('[data-preview-submit]'); cmd('wait', '--selector', '[data-preview-submit]:not([aria-disabled])'); };
const go = path => cmd('goto', '--url', base + path);
const picture = name => {
    const capture = cmd('screenshot');
    const source = capture.path || capture.filePath || capture.screenshotPath;
    if (!source) throw new Error('Screenshot did not return a file: ' + JSON.stringify(capture));
    copyFileSync(source, join(directory, name + '.png'));
    report.images.push({ file: name + '.png', ...data('({url:location.href,width:innerWidth,height:innerHeight,scroll:scrollY})') });
};
try {
    page = call('tab', 'create', '--worktree', worktree, '--url', base + '/Forecast').browserPageId;
    cmd('viewport', '--width', '1440', '--height', '1000');
    cmd('snapshot', '--interactive');
    fill('#ProfileName', 'QA Đ2 — Mai / hồ sơ A');
    fill('#Gross', '30000000');
    fill('#Source', 'Hợp đồng synthetic — Mai');
    action('AddPeriod');
    assert(active() === 'Periods_0__FromMonth', 'AddPeriod opens and focuses new salary period');
    fill('#ToMonth', 6); fill('#Periods_0__FromMonth', 7); fill('#Periods_0__ToMonth', 12); fill('#Periods_0__Gross', '40000000');
    action('AddBonus');
    assert(active() === 'Bonuses_1__Month', 'AddBonus opens and focuses new bonus');
    fill('#Bonuses_0__Amount', '5000000'); fill('#Bonuses_0__Source', 'Thưởng synthetic tháng 12');
    action('AddDependentPeriod');
    assert(active() === 'DependentPeriods_1__FromMonth', 'AddDependentPeriod opens and focuses new period');
    fill('#DependentPeriods_0__Count', 0);
    action('RemovePeriod');
    assert(read('document.activeElement.matches(\'button[formaction*="handler=AddPeriod"]\')'), 'RemovePeriod leaves focus at salary actions');
    assert(field('Bonuses_0__Amount') === '5.000.000' && field('DependentPeriods_0__Count') === '0', 'RemovePeriod preserves bonus and dependents');
    fill('#ToMonth', 12);
    selectMonth(12);
    assert(active() === 'Exceptions_11__Gross', 'SelectMonth focuses correct month');
    fill('#Exceptions_11__Gross', '45000000'); fill('#Exceptions_11__Insurance', '1234,50');
    fill('#Exceptions_11__Withheld', 0); fill('#Exceptions_11__Dependents', 0);
    click('#sua-thang details summary');
    fill('#Exceptions_11__Source', 'Phiếu synthetic — tháng 12');
    fill('#Exceptions_11__Note', 'Unicode: tiền lẻ được giữ nguyên');
    selectMonth(1);
    fill('#Exceptions_0__Gross', 0); fill('#Exceptions_0__Insurance', 0); fill('#Exceptions_0__Withheld', 0); fill('#Exceptions_0__Dependents', 0);
    assert(field('Exceptions_11__Insurance') === '1.234,50', 'Hidden month keeps vi-VN fractional money');
    action('ConfirmClearMonth');
    assert(read('document.activeElement.matches(\'button[formaction*="handler=ClearMonth"]\')'), 'Clear confirmation receives focus');
    click('#sua-thang fieldset button[formaction*="handler=SelectMonth"]'); idle();
    assert(field('Exceptions_0__Gross') === '0' && !read('!!document.querySelector(\'button[formaction*="handler=ClearMonth"]\')'), 'Cancel clear keeps zero and dismisses confirmation');
    action('ConfirmClearMonth'); action('ClearMonth');
    assert(field('Exceptions_0__Insurance') === '' && field('Exceptions_11__Insurance') === '1.234,50', 'ClearMonth clears only confirmed month');
    fill('#Exceptions_0__Gross', 0); fill('#Exceptions_0__Insurance', 0); fill('#Exceptions_0__Withheld', 0); fill('#Exceptions_0__Dependents', 0);
    cmd('keypress', '--key', 'Enter'); cmd('wait', '--text', 'Đã cập nhật xem trước. Thay đổi chưa được lưu.');
    assert(read('document.querySelectorAll(".monthly-preview tbody tr").length') === 12 && active() === 'Exceptions_0__Dependents', 'Enter previews in place without deleting periods');
    assert(read('document.querySelector(".monthly-preview tbody tr:nth-child(1)").textContent.includes("0 đ")'), 'Preview displays entered zero');
    assert(read('document.querySelector(".monthly-preview tbody tr:nth-child(2)").textContent.includes("Chưa nhập")'), 'Preview keeps missing amounts distinct from zero');
    save();
    report.profileA = field('ProfileId');
    assert(read('location.search.includes(document.getElementById("ProfileId").value)'), 'Saved URL matches profile A');
    for (const width of [320, 390, 1440, 1920]) {
        cmd('viewport', '--width', String(width), '--height', '1000');
        cmd('scrollintoview', '--selector', '#month-editor-heading');
        picture('forecast-editor-' + width);
        assert(read('document.documentElement.scrollWidth <= innerWidth'), 'No page overflow at ' + width);
        cmd('scrollintoview', '--selector', '#months-heading');
        picture('forecast-table-' + width);
    }
    cmd('viewport', '--width', '390', '--height', '844');
    cmd('set', 'media', '--reduced-motion', 'reduce');
    report.motion = data('({matches:matchMedia("(prefers-reduced-motion: reduce)").matches,duration:getComputedStyle(document.querySelector(".month-option")).transitionDuration})');
    assert(report.motion.matches && report.motion.duration === '0s', 'Reduced-motion disables month transition');
    const token = 'same-document-' + Date.now();
    read(`window.qaDocumentToken=${JSON.stringify(token)}`);
    click('[data-navigation-toggle]'); click('a[data-section-link][href="#nguoi-phu-thuoc"]');
    assert(read('window.qaDocumentToken') === token, 'Fragment navigation retains live document');
    assert(read('document.getElementById("primary-navigation").hidden'), 'Mobile menu closes after section navigation');
    fill('#Gross', '-1'); action('Save');
    assert(read('document.activeElement.matches(".error-summary")') && field('Gross') === '-1', 'Validation preserves attempted input and focuses summary');
    picture('forecast-validation-390');
    fill('#Gross', '31000000'); preview();
    assert(read('!document.querySelector(".error-summary") && document.querySelector("[data-action-status]").textContent === ""'), 'Successful Preview clears previous action failure');
    save();
    // Inject a rejected transport only in this test tab; do not set an entire browser context offline.
    read('window.qaFetch=window.fetch; window.fetch=()=>Promise.reject(new Error("QA transport failure"))');
    action('Save');
    assert(read('document.activeElement.matches(\'button[formaction*="handler=Save"]\')') && field('Gross') === '31.000.000', 'Transport failure restores focus and keeps input');
    assert(read('document.querySelector("[data-action-status]").textContent.includes("Không nhận được kết quả lưu")'), 'Uncertain save reports failure without claiming success');
    picture('forecast-network-error-390');
    read('window.fetch=window.qaFetch');
    // Keep one request pending to inspect loading and the double-submit guard.
    const revision = Number(field('Revision'));
    read('window.qaRequests=0;window.fetch=(...args)=>{window.qaRequests++;return new Promise(resolve=>{window.qaRelease=()=>resolve(window.qaFetch(...args));});}');
    click('button[formaction*="handler=Save"]');
    assert(read('document.querySelector("[data-forecast-form]").getAttribute("aria-busy") === "true" && document.querySelector(\'button[formaction*="handler=Save"]\').disabled'), 'Pending save exposes busy and disables controls');
    read('document.querySelector("[data-forecast-form]").requestSubmit();');
    assert(read('window.qaRequests') === 1, 'Pending save rejects second submit');
    read('window.qaRelease()'); idle(); read('window.fetch=window.qaFetch');
    assert(Number(field('Revision')) === revision + 1, 'Pending save updates exactly one revision');
    // Reopen a second profile and both stored documents through real routes.
    go('/Forecast'); fill('#ProfileName', 'QA Đ2 — Dũng / hồ sơ B'); fill('#Gross', '27000000'); save();
    report.profileB = field('ProfileId');
    assert(report.profileB !== report.profileA, 'Profiles A and B have independent IDs');
    go('/Forecast?id=' + report.profileA + '&month=12');
    assert(field('Gross') === '31.000.000' && field('Exceptions_11__Insurance') === '1.234,50' && field('Exceptions_11__Note') === 'Unicode: tiền lẻ được giữ nguyên', 'Reopened profile A retains payload and Unicode metadata');
    assert(read(`[...document.querySelectorAll('#primary-navigation a[href*="id="]')].every(a=>a.href.includes(${JSON.stringify(report.profileA)}))`), 'Profile navigation keeps current ID');
    go('/Forecast?id=' + report.profileB);
    assert(field('Gross') === '27.000.000' && field('Exceptions_11__Insurance') === '', 'Profile B does not inherit A data');
    cmd('set', 'media', '--reduced-motion', 'no-preference');
    go('/');
    fill('[data-monthly-common="gross"]', '30000000'); fill('[data-monthly-common="insurance"]', 0); fill('[data-monthly-common="withheld"]', 0);
    click('[data-monthly-review]'); click('[data-monthly-apply]');
    click('[data-monthly-select="11"]'); fill('[data-month-inputs="11"] [name="gross"]', '41000000');
    click('[data-monthly-undo]');
    assert(read('document.querySelector(\'[data-month-inputs="0"] [name="gross"]\').value === "" && document.querySelector(\'[data-month-inputs="11"] [name="gross"]\').value === "41.000.000"'), 'Bulk undo restores blanks and keeps separately edited month');
    picture('monthly-bulk-undo-390');
    report.console = cmd('console', '--limit', '30');
    report.passed = true;
} catch (error) {
    report.error = error.stack;
    process.exitCode = 1;
    console.error(error.message);
} finally {
    if (page) {
        try { cmd('set', 'media', '--reduced-motion', 'no-preference'); cmd('viewport', '--reset'); call('tab', 'close', '--page', page); }
        catch (error) { report.cleanupError = error.message; process.exitCode = 1; }
    }
    writeFileSync(resolve(directory, 'browser-qa.json'), JSON.stringify(report, null, 2) + '\n');
    console.log(JSON.stringify({ passed: report.passed, checks: report.checks.length, error: report.error }));
}
