document.addEventListener('DOMContentLoaded', function () {
    const searchForm = document.getElementById('searchForm');
    const btnSearch = document.getElementById('btnSearch');
    const btnText = document.getElementById('btnText');
    const btnSpinner = document.getElementById('btnSpinner');

    if (searchForm) {
        searchForm.addEventListener('submit', function (e) {
            const autorInput = document.querySelector('input[name="Autor"]');

            if (!autorInput) return;

            const value = autorInput.value.trim();

            if (value.length === 0) {
                e.preventDefault();
                showValidationError(autorInput, 'Debe ingresar el nombre del autor.');
                return;
            }

            if (value.length < 2) {
                e.preventDefault();
                showValidationError(autorInput, 'El nombre del autor debe tener al menos 2 caracteres.');
                return;
            }

            if (btnSearch && btnText && btnSpinner) {
                btnSearch.disabled = true;
                btnText.classList.add('d-none');
                btnSpinner.classList.remove('d-none');
            }
        });
    }

    function showValidationError(input, message) {
        input.classList.add('is-invalid');

        let feedback = input.parentElement.parentElement.querySelector('.text-danger');
        if (feedback) {
            feedback.textContent = message;
        }

        input.addEventListener('input', function handler() {
            input.classList.remove('is-invalid');
            if (feedback) feedback.textContent = '';
            input.removeEventListener('input', handler);
        });

        input.focus();
    }

    const autorInput = document.querySelector('input[name="Autor"]');
    if (autorInput) {
        autorInput.addEventListener('keydown', function (e) {
            if (e.key === 'Enter') {
                searchForm?.requestSubmit();
            }
        });
    }
});
