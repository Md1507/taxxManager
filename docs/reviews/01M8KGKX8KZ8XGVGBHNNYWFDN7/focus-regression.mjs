// Browser regression for the Save -> Tab path; uses only a separate synthetic host/tab.
import { spawnSync } from 'node:child_process';
import { writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';

const [orca, base, output, worktree] = process.argv.slice(2);
if (!orca || !base || !output || !worktree || !/^http:\/\/127\.0\.0\.1:5097$/.test(base)) {
    throw new Error('Usage: node focus-regression.mjs <orca.exe> http://127.0.0.1:5097 <result.json> <worktree>');
}
const call = (...args) => {
    const run = spawnSync(orca, [...args, '--json'], { cwd: tmpdir(), encoding: 'utf8', timeout: 30000 });
    if (run.error) throw run.error;
    const reply = JSON.parse(run.stdout);
    if (!reply.ok) throw new Error(JSON.stringify(reply.error));
    return reply.result;
};
let page;
const result = { timestamp: new Date().toISOString(), base, passed: false };
try {
    page = call('tab', 'create', '--worktree', worktree, '--url', base + '/Forecast').browserPageId;
    call('viewport', '--page', page, '--width', '1440', '--height', '900');
    call('snapshot', '--page', page, '--interactive');
    call('fill', '--page', page, '--selector', '#ProfileName', '--value', 'QA focus — synthetic');
    call('fill', '--page', page, '--selector', '#Gross', '--value', '30000000');
    call('scrollintoview', '--page', page, '--selector', 'button[formaction*="handler=Save"]');
    result.beforeSave = JSON.parse(call('eval', '--page', page, '--expression', `JSON.stringify({
        scroll: scrollY, saveTop: document.querySelector('button[formaction*="handler=Save"]').getBoundingClientRect().top
    })`).result);
    call('click', '--page', page, '--selector', 'button[formaction*="handler=Save"]');
    call('wait', '--page', page, '--text', 'Đã lưu hồ sơ.');
    result.afterSave = JSON.parse(call('eval', '--page', page, '--expression', `JSON.stringify({
        url: location.href, activeTag: document.activeElement.tagName,
        focusedSave: document.activeElement.matches('button[formaction*="handler=Save"]'),
        hasFocus: document.hasFocus(), scroll: scrollY, gross: document.getElementById('Gross').value,
        saveTop: document.querySelector('button[formaction*="handler=Save"]').getBoundingClientRect().top,
        profile: document.getElementById('ProfileId').value,
        status: document.querySelector('[data-action-status]').textContent
    })`).result);
    call('keypress', '--page', page, '--key', 'Tab');
    result.afterTab = JSON.parse(call('eval', '--page', page, '--expression', `JSON.stringify({
        activeTag: document.activeElement.tagName, activeId: document.activeElement.id,
        hasFocus: document.hasFocus(), scroll: scrollY
    })`).result);
    if (!result.afterSave.hasFocus || !result.afterTab.hasFocus) throw new Error('Browser did not receive native focus');
    if (!result.afterSave.focusedSave) throw new Error('Save lost focus after replacing form');
    if (Math.abs(result.afterSave.saveTop - result.beforeSave.saveTop) > 2) throw new Error('Save moved in viewport');
    if (result.afterTab.activeId === 'FromMonth' || result.afterTab.scroll < result.afterSave.scroll - 200) {
        throw new Error('Tab jumped back to the beginning of the editor');
    }
    if (result.afterSave.gross !== '30.000.000' || !result.afterSave.profile) throw new Error('Saved payload missing');
    result.passed = true;
} catch (error) {
    result.error = error.message;
    process.exitCode = 1;
} finally {
    if (page) {
        try { call('tab', 'close', '--page', page); }
        catch (error) { result.cleanupError = error.message; process.exitCode = 1; }
    }
    writeFileSync(output, JSON.stringify(result, null, 2) + '\n');
    console.log(JSON.stringify(result));
}
