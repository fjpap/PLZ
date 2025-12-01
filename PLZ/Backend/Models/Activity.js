const mongoose = require('mongoose');

const activitySchema = new mongoose.Schema({
    userId: {
        type: mongoose.Schema.Types.ObjectId,
        ref: 'User',
        required: true
    },
    type: {
        type: String,
        enum: ['workout', 'running', 'cycling', 'swimming', 'gym', 'yoga', 'other'],
        required: true
    },
    duration: {
        type: Number, // en minutos
        required: true
    },
    date: {
        type: Date,
        default: Date.now
    },
    notes: String,
    caloriesBurned: Number,
    distance: Number // en km
});

module.exports = mongoose.model('Activity', activitySchema);