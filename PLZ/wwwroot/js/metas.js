function mostrarModal() {
    document.getElementById('modalMeta').style.display = 'block';
    // Establecer fecha de inicio por defecto (hoy)
    const hoy = new Date().toISOString().split('T')[0];
    document.querySelector('[name="fechaInicio"]').value = hoy;
}

function cerrarModal() {
    document.getElementById('modalMeta').style.display = 'none';
    document.getElementById('formMeta').reset();
}

async function crearMeta(event) {
    event.preventDefault();
    hideAlert();

    const formData = new FormData(event.target);

    // Validar fechas
    const fechaInicio = new Date(formData.get('fechaInicio'));
    const fechaFin = new Date(formData.get('fechaFin'));

    if (fechaFin <= fechaInicio) {
        showAlert('La fecha de fin debe ser posterior a la fecha de inicio', 'danger');
        return false;
    }

    const data = {
        titulo: formData.get('titulo'),
        descripcion: formData.get('descripcion'),
        metaValor: formData.get('metaValor'),
        tipoMeta: formData.get('tipoMeta'),
        fechaInicio: formData.get('fechaInicio'),
        fechaFin: formData.get('fechaFin')
    };

    try {
        const response = await fetch('/Metas/Crear', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
            },
            body: new URLSearchParams(data)
        });

        const result = await response.json();

        if (result.success) {
            showAlert(result.message, 'success');
            setTimeout(() => {
                location.reload();
            }, 1500);
        } else {
            showAlert(result.message, 'danger');
        }
    } catch (error) {
        showAlert('Error al crear meta', 'danger');
    }

    return false;
}

async function eliminarMeta(id) {
    if (!confirm('¿Estás seguro de eliminar esta meta?')) {
        return;
    }

    try {
        const response = await fetch('/Metas/Eliminar', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
            },
            body: `id=${id}`
        });

        const result = await response.json();

        if (result.success) {
            showAlert(result.message, 'success');
            setTimeout(() => {
                location.reload();
            }, 1500);
        } else {
            showAlert(result.message, 'danger');
        }
    } catch (error) {
        showAlert('Error al eliminar meta', 'danger');
    }
}

function showAlert(message, type) {
    const alertHtml = `
        <div class="alert alert-${type} show">
            ${message}
        </div>
    `;
    document.getElementById('alertContainer').innerHTML = alertHtml;

    setTimeout(() => {
        hideAlert();
    }, 5000);
}

function hideAlert() {
    document.getElementById('alertContainer').innerHTML = '';
}

// Cerrar modal al hacer clic fuera
window.onclick = function (event) {
    const modal = document.getElementById('modalMeta');
    if (event.target == modal) {
        cerrarModal();
    }
}

// Animar barras de progreso al cargar
document.addEventListener('DOMContentLoaded', function () {
    const progressBars = document.querySelectorAll('.progress-fill');
    progressBars.forEach((bar, index) => {
        const targetWidth = bar.style.width;
        bar.style.width = '0%';
        setTimeout(() => {
            bar.style.width = targetWidth;
        }, index * 100);
    });
});