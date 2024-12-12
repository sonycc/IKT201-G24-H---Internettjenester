let totalAmount = 0;

function showTransactionModal() {
    document.getElementById("transactionModal").style.display = "block";
}

function showExpenseModal() {
    document.getElementById("expenseModal").style.display = "block";
}

function showExpenseEditModal() {
    document.getElementById("expenseEditModal").style.display = "block";
}

document.querySelectorAll('.exit-button').forEach(button => {
    button.addEventListener('click', function() {
        try {
            const modal = this.closest('.modal'); // 
            if (!modal) throw new Error('Modal not found');

            const form = modal.querySelector('form');
            if (form) {
                form.reset(); 
            }

            modal.style.display = 'none'; 
        } catch (error) {
            console.error('An error occurred while closing the modal:', error);
        }
    });
});
