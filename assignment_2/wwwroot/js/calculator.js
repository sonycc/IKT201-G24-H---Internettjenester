
const display = document.getElementById("display");

var sum = "";
var currentOperator = "";

// Adds an event listener to the test button. 
// If button no scream, program no work
document.addEventListener('DOMContentLoaded', function() {
    const alertButton = document.getElementById('alertButton');
    alertButton.addEventListener('click', function() {
        alert('Button clicked!');
    });
});

// Add event listeners to all elements with the class "operator"
document.addEventListener('DOMContentLoaded', () => {
    const operators = document.querySelectorAll('.operator');
    operators.forEach(operator => {
        operator.addEventListener('click', handleOperatorClick);
    });
});


// Function to handle the click event
function handleOperatorClick(event) {
    console.log('Operator element clicked:', event.target);
    
    switch (event.target.id) {
        case "zero":
            display.innerHTML += "0";
            break;
            
        case "one":
            display.innerHTML += "1"
            break;
            
        case "two":
            display.innerHTML += "2"
            break;
        
        case "three":
            display.innerHTML += "3"
            break;
        
        case "four":
            display.innerHTML += "4"
            break;
            
        case "five":
            display.innerHTML += "5"
            break;
            
        case "six":
            display.innerHTML += "6"
            break;
            
        case "seven":
            display.innerHTML += "7"
            break;
            
        case "eight":
            display.innerHTML += "8"
            break;
            
        case "nine":
            display.innerHTML += "9"
            break;
                                    
        case "plus":
            calculate();
            currentOperator = "+";
            break;
            
        case "minus":
            calculate();
            currentOperator = "-";
            break;
        
        case "divide":
            calculate();
            currentOperator = "/";
            break;
        
        case "multiply":
            calculate();
            currentOperator = "*";
            break;

        case "equals":
            calculate();
            currentOperator = "=";
            display.innerHTML = sum;
            break;

        case "clear":
            clear();
            currentOperator = "=";
            break;

        case "reset":
            reset();
            currentOperator = "=";
            display.innerHTML = sum;
            break;
    }
}


function calculate(){
    try {
        if (currentOperator === "="){
            return
        }
        let result = eval(sum.toString() + currentOperator +  display.innerHTML.toString());
        display.innerHTML = "";
        sum = result;

    } catch (e) {
        console.log(e);
    }
}

function clear(){
    sum = ""
    display.innerHTML = sum;
}

function reset(){
    display.innerHTML = sum;
}


// This is the Calculator.js file