

const tips = [
    "Track your spending daily to understand where your money goes.",
    "Set a budget for eating out and stick to it.",
    "Automate your savings to build wealth effortlessly.",
    "Review subscriptions monthly and cancel what you don't need.",
    "Remember that every month is different.",
    "Your budgeting won't be perfect the first or second month, but you will get there!",
    "Go grocery-shopping for the whole week."
];

function showNewTip() {
    const tip = document.querySelector('.budgeting-tip');
    tip.textContent = tips[Math.floor(Math.random() * tips.length)];
    tip.classList.remove('show');
    setTimeout(() => {
        tip.classList.add('show');
    }, 50);
}