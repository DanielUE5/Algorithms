import random
letters = ['a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z', 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z']
numbers = ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9']
symbols = ['!', '#', '$', '%', '&', '(', ')', '*', '+']

pypassword_generator = True
while pypassword_generator:
    # 0 as a value is still acceptable
    print("Welcome to the PyPassword Generator!")
    try:
        nr_letters = int(input("How many letters would you like in your password?\n"))
        nr_symbols = int(input("How many symbols would you like?\n"))
        nr_numbers = int(input("How many numbers would you like?\n"))

        if nr_letters < 0 or nr_symbols < 0 or nr_numbers < 0:
            print("Invalid input. Must be a non-negative integer, please try again.")
            continue

    except ValueError:
        print("Invalid input. Must be a non-negative integer, please try again.")
        continue

    password = ""
    password = ''.join(random.sample(password, len(password))) # Shuffle all chars while keeping the password as a string.

    for letter in range(1, nr_letters + 1):
        password += random.choice(letters)
    for symbol in range(1, nr_symbols + 1):
        password += random.choice(symbols)
    for number in range(1, nr_numbers + 1):
        password += random.choice(numbers)

    print(f"Your password is {password}")
    pypassword_generator = input(f"Would you like to continue ? (y/n)").lower()
    if pypassword_generator == "y":
        pypassword_generator = True
    elif pypassword_generator == "n":
        print("Don't forget to not share your password!")
        pypassword_generator = False
    else:
        print("Invalid input, program terminated.")
        break