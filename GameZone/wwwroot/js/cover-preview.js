document.addEventListener("DOMContentLoaded", function () {
	document.getElementById("Cover").addEventListener("change", function (event) {
		document.querySelector(".cover-preview").src = URL.createObjectURL(this.files[0]);
		document.querySelector(".cover-preview").classList.remove("d-none");
	});
});