/*
Code Readability Demonstration Program
Showcases best practices in code organization, naming conventions, and documentation
while reversing a message and counting character occurrences.
*/


// Store the original message that will be processed
// Using a descriptive variable name for clarity
string originalMessage = "The quick brown fox jumps over the lazy dog.";

// Convert the string to a character array to enable manipulation
// Character arrays are mutable, unlike strings which are immutable
char[] message = originalMessage.ToCharArray();

// Reverse the order of all characters in the array
// This method modifies the array in place
Array.Reverse(message);

// Initialize a counter to track occurrences of the target character
int letterCount = 0;

// Iterate through each character in the reversed message
foreach (char letter in message)
{
    // Check if the current character matches our target character 'o'
    // Case-sensitive comparison
    if (letter == 'o')
    {
        letterCount++;
    }
}

// Reconstruct a string from the reversed character array
// Using the String constructor that accepts a char array
string newMessage = new String(message);

// Output the reversed message to the console
Console.WriteLine(newMessage);

// Display the frequency count of the target character
// Using string interpolation for readable output formatting
Console.WriteLine($"'o' appears {letterCount} times.");