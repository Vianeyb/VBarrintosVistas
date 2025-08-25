// Ejecutar al cargar el DOM
$(document).ready(function () {

    $("#taskInput").on("keydown", function (e) {
        if (e.key === "Enter") {
            Agregar();
        }
    });

    
    $(document).on("click", ".markBtn", function () {
        $(this).parent().toggleClass("done");
    });


    $(document).on("click", ".deleteBtn", function () {
        $(this).parent().remove();
    });

    $(document).on("contextmenu", "#lista li", function (e) {
        e.preventDefault();
        alert("Tarea: " + $(this).text());
    });
});


function Agregar(inputs) {
    var tarea = document.getElementById("taskInput").value;
    console.log(tarea);
    if (tarea !== "") {
        $("#lista").append(` <li> ${tarea}
        <button class="markBtn" >✔</button>
        <button class="deleteBtn">🗑</button> </li>`)   
    }
   
    $("#taskInput").val("");
}
