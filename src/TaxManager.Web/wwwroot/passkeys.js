(() => {
    'use strict';
    const form = document.querySelector('[data-passkey-form]');
    if (form) {
        const feedback = form.querySelector('[data-passkey-feedback]');
        const show = (text, error = false) => {
            feedback.hidden = false;
            feedback.textContent = text;
            feedback.classList.toggle('error', error);
            if (error) feedback.focus();
        };
        const request = async (handler, data) => {
            const url = new URL(form.action || location.href);
            url.searchParams.set('handler', handler);
            const response = await fetch(url, { method: 'POST', body: data, credentials: 'same-origin', headers: { Accept: 'application/json' } });
            if (!response.headers.get('content-type')?.includes('application/json')) throw new Error('Phiên đã hết hạn. Mở lại trang rồi thử lại.');
            const body = await response.json();
            if (!response.ok) throw new Error(body.error || 'Chưa hoàn tất passkey. Thử lại.');
            return body;
        };
        form.addEventListener('submit', async event => {
            const button = event.submitter;
            if (!button?.hasAttribute('data-passkey-start')) return;
            event.preventDefault();
            if (form.getAttribute('aria-busy') === 'true') return;
            const creating = form.dataset.passkeyForm === 'create';
            if (!window.isSecureContext || !window.PublicKeyCredential || !navigator.credentials ||
                !PublicKeyCredential.parseCreationOptionsFromJSON || !PublicKeyCredential.parseRequestOptionsFromJSON || !PublicKeyCredential.prototype.toJSON) {
                show('Trình duyệt này chưa hỗ trợ passkey. Cập nhật trình duyệt hoặc dùng mật khẩu, Google hay mã dự phòng.', true);
                return;
            }
            button.disabled = true;
            form.setAttribute('aria-busy', 'true');
            try {
                const data = new FormData(form);
                show('Đang chuẩn bị passkey…');
                const options = await request('Options', data);
                const password = form.querySelector('input[name="Password"]');
                if (password) password.value = '';
                data.delete('Password');
                show('Xác nhận trong cửa sổ của thiết bị.');
                const credential = creating
                    ? await navigator.credentials.create({ publicKey: PublicKeyCredential.parseCreationOptionsFromJSON(options) })
                    : await navigator.credentials.get({ publicKey: PublicKeyCredential.parseRequestOptionsFromJSON(options) });
                if (!credential) throw new Error('Chưa nhận được passkey. Thử lại khi bạn sẵn sàng.');
                data.set('CredentialJson', JSON.stringify(credential.toJSON()));
                const result = await request('Complete', data);
                const destination = new URL(result.redirect, location.origin);
                if (destination.origin !== location.origin) throw new Error('Chưa mở được trang tiếp theo. Đăng nhập lại để tiếp tục.');
                location.assign(destination.href);
            } catch (error) {
                show(error.name === 'NotAllowedError' || error.name === 'AbortError'
                    ? 'Bạn đã hủy hoặc thiết bị chưa xác nhận. Có thể thử lại hoặc dùng cách đăng nhập khác.'
                    : error instanceof TypeError ? 'Chưa kết nối được. Kiểm tra kết nối rồi thử lại.' : error.message || 'Chưa hoàn tất passkey. Thử lại.', true);
            } finally {
                button.disabled = false;
                form.removeAttribute('aria-busy');
            }
        });
    }
    document.querySelector('[data-copy-recovery]')?.addEventListener('click', async () => {
        const status = document.querySelector('[data-copy-status]');
        status.hidden = false;
        try {
            const codes = [...document.querySelectorAll('.recovery-code-list code')].map(code => code.textContent).join('\n');
            await navigator.clipboard.writeText(codes);
            status.textContent = 'Đã sao chép. Lưu mã ở nơi riêng rồi xóa nội dung clipboard khi xong.';
        } catch { status.textContent = 'Chưa sao chép được. Bạn có thể chọn và lưu các mã trực tiếp.'; }
    });
})();
