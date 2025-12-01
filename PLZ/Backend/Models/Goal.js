const goalSchema = new mongoose.Schema({
    userId: {
        type: mongoose.Schema.Types.ObjectId,
        ref: 'User',
        required: true
    },
    title: {
        type: String,
        required: true
    },
    target: {
        type: Number,
        required: true
    },
    current: {
        type: Number,
        default: 0
    },
    unit: {
        type: String,
        enum: ['hours', 'activities', 'km', 'calories'],
        default: 'activities'
    },
    deadline: Date,
    completed: {
        type: Boolean,
        default: false
    },
    createdAt: {
        type: Date,
        default: Date.now
    }
});

module.exports = mongoose.model('Goal', goalSchema);