// Add event listeners to toggle between login and signup forms
document.getElementById('show-signup').addEventListener('click', function (e) {
    e.preventDefault();
    document.getElementById('flip-circle-container').classList.add('flip');
});

document.getElementById('show-login').addEventListener('click', function (e) {
    e.preventDefault();
    document.getElementById('flip-circle-container').classList.remove('flip');
});
