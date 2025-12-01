const nodemailer = require('nodemailer');

// Configurar transporter (usa variables de entorno)
const transporter = nodemailer.createTransport({
    service: 'gmail', // o tu servicio preferido
    auth: {
        user: process.env.EMAIL_USER,
        pass: process.env.EMAIL_PASSWORD
    }
});

const sendReminderEmail = async (userEmail, reminderData) => {
    const mailOptions = {
        from: process.env.EMAIL_USER,
        to: userEmail,
        subject: '🏋️ Recordatorio de Ejercicio - FitnessApp',
        html: `
      <div style="font-family: Arial, sans-serif; padding: 20px; background-color: #f5f5f5;">
        <div style="max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; padding: 30px;">
          <h2 style="color: #6366f1;">¡Es hora de ejercitarte! 💪</h2>
          <p style="font-size: 16px; color: #333;">
            ${reminderData.message || 'No olvides tu sesión de ejercicio programada.'}
          </p>
          <div style="margin: 20px 0; padding: 15px; background-color: #f0f0ff; border-radius: 5px;">
            <p style="margin: 5px 0;"><strong>Hora:</strong> ${reminderData.time}</p>
            <p style="margin: 5px 0;"><strong>Tipo:</strong> ${reminderData.