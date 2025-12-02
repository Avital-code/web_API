
<<<<<<< HEAD
async function GetIn() {
=======
async function user() {
>>>>>>> 2af8f0e94e341ff55e70c5581ac1443b7ee5b926
    const username = document.querySelector("#userName");
    const password = document.querySelector("#pass")
    const firstName = document.querySelector("#firstName")
    const lastName = document.querySelector("#lastName")

    const newUser = {
        Email: username.value,
        Password: password.value,
        FirstName: firstName.value,
        LastName: lastName.value,
    };

    console.log("in post 0")
    try {
        const response = await fetch('https://localhost:44350/api/users',
            {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(newUser)
            });
        if (response.ok) {
<<<<<<< HEAD
            const data = await response.json();
=======
            const data = await response;
>>>>>>> 2af8f0e94e341ff55e70c5581ac1443b7ee5b926
            sessionStorage.setItem("User", JSON.stringify(data))
            console.log('Post data:', data);
            alert("המשתמש נרשם בהצלחה")
        }
<<<<<<< HEAD
        else if (response.status == 400) {
            alert(`❗Your password is too weak`)
        }
=======
>>>>>>> 2af8f0e94e341ff55e70c5581ac1443b7ee5b926
        else {
            throw new Error(`HTTP error! status"${response.status}"`)
        }
    }
<<<<<<< HEAD
    catch (e) {
=======
     catch (e) {
>>>>>>> 2af8f0e94e341ff55e70c5581ac1443b7ee5b926
        console.log(e)
    }
    localStorage.setItem("user", JSON.stringify(newUser));
    let userObject = localStorage.getItem("user");
    let currentUser = JSON.parse(userObject);
}

<<<<<<< HEAD

=======
>>>>>>> 2af8f0e94e341ff55e70c5581ac1443b7ee5b926
async function login() {
    const username = document.querySelector("#userName1");
    const password = document.querySelector("#pass1")

    const existUser = {
        Email: username.value,
        Password: password.value,
    };
    try {
        const response = await fetch('/api/users/login',
            {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(existUser)
            });
        if (!response.ok) {
            throw new Error(`HTTP error! status"${response.status}"`)
        }
        if (response.status == 204) {
            alert("המשתמש לא קים במערכת")
        }
        const data = await response.json();
        sessionStorage.setItem("User", JSON.stringify(data))
        console.log('Post data:', data);
        window.location.href = "update.html"
    }
    catch (e) {
        console.log(e)
    }
}

<<<<<<< HEAD
document.addEventListener('DOMContentLoaded', () => {
    const button = document.getElementById('checkPasswordButton')
    if (button) {
        button.addEventListener('click', CheckPasswordStrength)
    }
})


async function CheckPasswordStrength() {
    console.log("check password")
    let password = document.querySelector("#pass").value
    const progressBar = document.querySelector(".progressBar")

    try {
            const response = await fetch('/api/passwords/CheckPasswordStrength',
            {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(password)
            })

        if (!response.ok) {
            throw new Error(`HTTP error! status ${response.status}`)
        }

        if (response.status === 204) {
            console.warn("הסיסמה ריקה או חלשה מדי, אין נתונים מהשרת.")
            progressBar.value = 0
            return null
        }


        const passwordData = await response.json()
        const strength = passwordData.strength

        if (typeof strength === 'number' && isFinite(strength)) {
            progressBar.value = strength * 25
        } else {
            console.error("הערך 'Strength' שהתקבל אינו מספר חוקי:", strength)
            progressBar.value = 0
        }

        console.log('Post data:', passwordData)
        return passwordData
    }
    catch (e) {
        console.error("שגיאה במהלך בדיקת חוזק הסיסמה:", e)
        const progressBar = document.querySelector(".progressBar")
        if (progressBar) {
            progressBar.value = 0
        }
        return null
    }
}





=======
>>>>>>> 2af8f0e94e341ff55e70c5581ac1443b7ee5b926


