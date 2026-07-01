
let table = new DataTable('#tablaDeInventario');

$(document).ready(function () {

	$('#alertaSimple').click(function () {
		alert('Hola mundo');
	});

	$('#alertaSweet').click(function () {
		Swal.fire({
			title: "Good job!",
			text: "Hola mundo!",
			icon: "success"
		});

	});


});
