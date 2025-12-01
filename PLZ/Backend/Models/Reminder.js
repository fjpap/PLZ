const reminderSchema = new mongoose.Schema({
    userId: {
        type: mongoose.Schema.Types.ObjectId,
        ref: 'User',
        required: true
    },
    type: {
        type: String,
        enum: ['daily', 'weekly', 'custom'],
        default: 'daily'
    },
    time: String, // formato "HH:MM"
    days: [Number], // 0-6, donde 0 es domingo
    message: String,
    active: {
        type: Boolean,
        default: true
    }
});

module.exports = mongoose.model('Reminder', reminderSchema);