$(document).ready(function () {







    $("#idBuscarCliente").click(function () {
        const numeroBuscado = $("#inputBuscar").val();

        if (numeroBuscado === "") {
            alert("Escriba un numero");
            return;
        }

        $.ajax({
            url: '/Banco/ObtenerClientePorIdentificacion',
            type: 'GET',
            data: { identificacion: numeroBuscado },
            success: function (e) {
                if (e.success) {
                    console.log(e.cliente);
                    $("#nombrEncontrado").text("Nombre : " + e.cliente.Nombres + " " + e.cliente.Apellidos);
                    $("#cuentaEncontrada").text("Numero de cuenta: "+e.cliente.NumeroCuenta);
                    $("#SaldoEncontrado").text("Saldo actual: " + e.cliente.Saldo);

                    $("#idClienteTransaccion").val(e.cliente.CuentaId);

                    cargarTransacciones(e.cliente.CuentaId);

                } else {
                    alert(e.mensaje);
                }
            }, error: function (e) {
                console.log(e);
            }
        })
    })





    $("#movimiento").click(function () {
        const seleccion = $("#seleccion").val();
        const idCuenta = $("#idClienteTransaccion").val();
        const monto = $("#monto").val();
        const descripcion = $("#descripcion").val();
        console.log("seleccion", seleccion);
        console.log("monto", monto);
        console.log("idCuenta", idCuenta);

        if (!seleccion || !idCuenta || !monto || !descripcion) {
            alert("Todos los campos son obligatorios");
            return;
        }

        if (monto > 1499) {
            alert("Valor muy alto");
            return;
        }

        $.ajax({
            url: '/Banco/InsertarTransaccion',
            type: 'POST',
            data: {
                cuentaId: idCuenta,
                tipoTransaccion: seleccion,
                monto: monto,
                descripcion: descripcion
            }, success: function (e) {
                if (e.success) {
                    if (e.saldoActual < 500) {

                        $("#SaldoEncontrado")
                            .text("Saldo actual: " + e.saldoActual)
                            .css("color", "red");

                    } else if (e.saldoActual < 5000) {

                        $("#SaldoEncontrado")
                            .text("Saldo actual: " + e.saldoActual)
                            .css("color", "orange");

                    } else {

                        $("#SaldoEncontrado")
                            .text("Saldo actual: " + e.saldoActual)
                            .css("color", "green");
                    }

                    cargarTransacciones(idCuenta);
                    

                } else {
                    alert(e.mensaje);
                }
            }, error: function (e) {
                console.log(e)
            }
        })
    })



    function cargarTransacciones(cuentaId) {

        $("#tablaMovimientos").html("");

        $.ajax({
            url: '/Banco/ObtenerTransaccionesPorCuenta',
            type: 'GET',
            data: { cuentaId: cuentaId },
            success: function (r) {

                if (r.success) {

                    r.transacciones.forEach(t => {

                        $("#tablaMovimientos").append(`
                        <tr>
                            <td>${t.TransaccionId}</td>
                            <td>${t.Tipo}</td>
                            <td>${t.Monto}</td>
                            <td>${t.SaldoAnterior}</td>
                            <td>${t.SaldoNuevo}</td>
                            <td>${t.Descripcion}</td>
                        </tr>
                    `);

                    });

                }

            }
        });

    }






})


