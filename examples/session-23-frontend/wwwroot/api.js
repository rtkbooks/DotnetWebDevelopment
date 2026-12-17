export async function postJson(path, data, messages = {}) {
  let response;
  try {
    response = await fetch(path, {
      method: 'POST',
      credentials: 'same-origin',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(data)
    });
  } catch {
    throw new Error('ارتباط با سرور برقرار نشد. دوباره تلاش کنید.');
  }

  if (!response.ok) {
    throw new Error(messages[response.status] ?? `درخواست انجام نشد (${response.status}).`);
  }
}

export function bindForm(onSubmit) {
  const form = document.querySelector('form');
  const submitButton = form.querySelector('button[type="submit"]');
  const feedback = document.querySelector('#feedback');

  form.addEventListener('submit', async event => {
    event.preventDefault();
    if (submitButton.disabled) return;

    submitButton.disabled = true;
    feedback.classList.remove('error');
    feedback.textContent = 'در حال ارسال درخواست…';

    try {
      await onSubmit(new FormData(form));
    } catch (error) {
      feedback.classList.add('error');
      feedback.textContent = error.message;
      submitButton.disabled = false;
    }
  });
}
