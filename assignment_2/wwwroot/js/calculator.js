// Get the display element
let display = document.getElementById('display');

// Initialize variables
let currentValue = '';
let previousValue = '';
let operator = null;

// Function to update the display
function updateDisplay(value) {
    display.innerText = value;
}

// Function for Number buttons
function inputNumber(num) {
    currentValue += num;
    updateDisplay(currentValue);
}

// Operator functions
function setOperator(op) {
    // Handle cases where the user presses multiple operators in a row (like "5++" or "5+-")
    if (currentValue === '' && previousValue !== '') {
        // Replace previous operator with the new one, e.g. "5++" becomes "5+"
        operator = op;
        return;
    }

    // Handle case of "5+-" -> replace it with "5-"
    if (currentValue === '' && previousValue === '') return; // Prevent setting operator at start

    if (previousValue !== '') {
        calculate();
    }

    operator = op;
    previousValue = currentValue;
    currentValue = '';
}


function calculate() {
    if (previousValue === ''
        || currentValue === ''
        || operator === null) {
        return;
    }

    let result;
    let prev = parseFloat(previousValue);
    let curr = parseFloat(currentValue);

    switch (operator) {
        case '+':
            result = prev + curr;
            break;
        case '-':
            result = prev - curr;
            break;
        case '*':
            result = prev * curr;
            break;
        case '/':
            result = prev / curr;
            break;
        case '%':
            result = prev % curr;
            break;
    }

    currentValue = result.toString();
    operator = null;
    previousValue = '';
    updateDisplay(currentValue);
}

function btn_precentage() {
    setOperator('%');
}

function btn_clear() {
    currentValue = '';
    updateDisplay('0');
}

function btn_reset() {
    currentValue = '';
    previousValue = '';
    operator = null;
    updateDisplay('0');
}

// Number buttons
function btn_zero() { inputNumber('0'); }
function btn_one() { inputNumber('1'); }
function btn_two() { inputNumber('2'); }
function btn_three() { inputNumber('3'); }
function btn_four() { inputNumber('4'); }
function btn_five() { inputNumber('5'); }
function btn_six() { inputNumber('6'); }
function btn_seven() { inputNumber('7'); }
function btn_eight() { inputNumber('8'); }
function btn_nine() { inputNumber('9'); }

// Operator buttons
function btn_plus() { setOperator('+'); }
function btn_multiply() { setOperator('*'); }
function btn_divide() { setOperator('/'); }
function btn_minus() { setOperator('-'); }

function btn_equals() { calculate(); }

// Special buttons
function btn_revert() {
    if (currentValue !== '') {
        currentValue = (parseFloat(currentValue) * -1).toString();
        updateDisplay(currentValue);
    }
}

function btn_decimal() {
    if (!currentValue.includes('.')) {
        currentValue += '.';
        updateDisplay(currentValue);
    }
}
