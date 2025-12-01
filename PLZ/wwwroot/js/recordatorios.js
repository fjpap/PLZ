// ============================================
// 17. CREAR: wwwroot/js/recordatorios.js
// ============================================

function mostrarModal() {
    document.getElementById('modalRecordatorio').style.display = 'block';
    actualizarDias(); // Configurar días por defecto
}

function cerrarModal() {
    document.getElementById('modalRecordatorio').style.display = 'none';
    document.getElementById('formRecordatorio').reset();
}

function actualizarDias() {
    const tipo = document.getElementById('tipoRecordatorio').value;
    const diasGroup = document.getElementById('diasGroup');
    const checkboxes = document.querySelectorAll('.dia-check');

    // Desmarcar todos
    checkboxes.forEach(cb => cb.checked = false);

    if (tipo === 'Diario') {
        // Marcar todos los días de lunes a viernes
        checkboxes.forEach((cb, index) => {
            if (index < 5) cb.checked = true;
        });
    } else if (tipo === 'Semanal') {
        // Marcar solo lunes
        checkboxes[0].checked = true;
    }
    // Para personalizado, dejar que el usuario seleccione
}

async function crearRecordatorio(event) {
    event.preventDefault();
    hideAlert();

    const formData = new FormData(event.target);

    // Obtener días seleccionados
    const diasSeleccionados = Array.from(document.querySelectorAll('.dia-check:checked'))
        .map(cb => cb.value)
        .join(',');

    if (!diasSeleccionados) {
        showAlert('Debes seleccionar al menos un día', 'danger');
        return false;
    }

    const data = {
        tipoRecordatorio: formData.get('tipoRecordatorio'),
        horaEnvio: formData.get('horaEnvio'),
        diasSemana: diasSeleccionados,
        mensaje: formData.get('mensaje')
    };

    try {
        const response = await fetch('/Recordatorios/Crear', {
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
        showAlert('Error al crear recordatorio', 'danger');
    }

    return false;
}

async function cambiarEstado(id) {
    try {
        const response = await fetch('/Recordatorios/CambiarEstado', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
            },
            body: `id=${id}`
        });

        const result = await response.json();

        if (result.success) {
            showAlert('Estado actualizado', 'success');
            setTimeout(() => {
                location.reload();
            }, 1000);
        } else {
            showAlert(result.message, 'danger');
        }
    } catch (error) {
        showAlert('Error al cambiar estado', 'danger');
    }
}

async function eliminarRecordatorio(id) {
    if (!confirm('¿Estás seguro de eliminar este recordatorio?')) {
        return;
    }

    try {
        const response = await fetch('/Recordatorios/Eliminar', {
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
        showAlert('Error al eliminar recordatorio', 'danger');
    }
}

async function enviarPrueba(id) {
    if (!confirm('¿Enviar un email de prueba a tu correo?')) {
        return;
    }

    showAlert('Enviando email de prueba...', 'info');

    try {
        const response = await fetch('/Recordatorios/EnviarPrueba', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
            },
            body: `id=${id}`
        });

        const result = await response.json();

        if (result.success) {
            showAlert(result.message, 'success');
        } else {
            showAlert(result.message, 'danger');
        }
    } catch (error) {
        showAlert('Error al enviar email de prueba', 'danger');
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
    const modal = document.getElementById('modalRecordatorio');
    if (event.target == modal) {
        cerrarModal();
    }
}
