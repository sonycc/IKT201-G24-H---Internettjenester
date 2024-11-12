let totalAmount = 0;

function showTransactionModal() {
    document.getElementById("transactionModal").style.display = "block";
}

function showExpenseModal() {
    document.getElementById("expenseModal").style.display = "block";
}

function addTransaction() {
    const date = document.getElementById("transactionDate").value;
    const amount = parseFloat(document.getElementById("transactionAmount").value);

    if (!isNaN(amount)) {
        totalAmount += amount;
        updateTotalAmount();

        const transactionTable = document.getElementById("transactionTable");
        transactionTable.insertAdjacentHTML(
            "beforeend",
            `<div class="table-cell">${date}</div>
             <div class="table-cell">Penger inn</div>
             <div class="table-cell">${amount.toFixed(2)}</div>
             <div class="table-cell"><button class="delete-button" onclick="deleteTransaction(this, ${amount})">Slett</button></div>`
        );

        document.getElementById("transactionModal").style.display = "none";
    }
}

function addExpense() {
    const description = document.getElementById("expenseDescription").value;
    const amount = parseFloat(document.getElementById("expenseAmount").value);

    if (!isNaN(amount)) {
        totalAmount -= amount;
        updateTotalAmount();

        const expenseTable = document.getElementById("expenseTable");
        expenseTable.insertAdjacentHTML(
            "beforeend",
            `<div class="table-cell">${description}</div>
             <div class="table-cell">${amount.toFixed(2)}</div>
             <div class="table-cell"><button class="delete-button" onclick="deleteExpense(this, ${amount})">Slett</button></div>`
        );

        document.getElementById("expenseModal").style.display = "none";
    }
}

function deleteTransaction(button, amount) {
    totalAmount -= amount;
    updateTotalAmount();
    button.parentElement.parentElement.remove();
}

function deleteExpense(button, amount) {
    totalAmount += amount;
    updateTotalAmount();
    button.parentElement.parentElement.remove();
}

function updateTotalAmount() {
    document.getElementById("totalAmount").textContent = `${totalAmount.toFixed(2)}`;
}
