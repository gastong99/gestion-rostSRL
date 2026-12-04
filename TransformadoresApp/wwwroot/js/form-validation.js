(function() {
    "use strict";

    // =====================
    // JQUERY VALIDATION: IDIOMA Y REGEX UNICODE
    // =====================

    function configureJQueryValidation() {
        const $ = window.jQuery;

        if (!$ || !$.validator) {
            return;
        }

        // Localizar los mensajes genéricos que utiliza jQuery Validate
        // cuando una regla proviene de atributos HTML (por ejemplo, required).
        $.extend($.validator.messages, {
            required: "Este campo es obligatorio.",
            remote: "Corregí este campo.",
            email: "Ingresá un correo electrónico válido.",
            url: "Ingresá una URL válida.",
            date: "Ingresá una fecha válida.",
            dateISO: "Ingresá una fecha válida (ISO).",
            number: "Ingresá un número válido.",
            digits: "Ingresá solo números.",
            creditcard: "Ingresá un número de tarjeta válido.",
            equalTo: "Ingresá el mismo valor nuevamente.",
            maxlength: $.validator.format("No ingreses más de {0} caracteres."),
            minlength: $.validator.format("Ingresá al menos {0} caracteres."),
            rangelength: $.validator.format("Ingresá entre {0} y {1} caracteres."),
            range: $.validator.format("Ingresá un valor entre {0} y {1}."),
            max: $.validator.format("Ingresá un valor menor o igual a {0}."),
            min: $.validator.format("Ingresá un valor mayor o igual a {0}."),
            step: $.validator.format("Ingresá un múltiplo de {0}.")
        });

        // RegularExpressionAttribute de .NET utiliza categorías Unicode como
        // \p{L} y \p{M}. Unobtrusive v4 compila el patrón sin la bandera "u",
        // por lo que el navegador rechaza incluso textos ASCII válidos.
        // Reemplazamos solamente el método cliente para mantener el mismo
        // patrón de DataAnnotations y evaluarlo en modo Unicode.
        $.validator.addMethod("regex", function(value, element, pattern) {
            if (this.optional(element)) {
                return true;
            }

            try {
                return new RegExp(pattern, "u").test(value);
            } catch (error) {
                console.error("No se pudo interpretar una regla de validación regex:", pattern, error);
                return false;
            }
        }, "El formato ingresado no es válido.");
    }

    configureJQueryValidation();

    // =====================
    // CLEAR
    // =====================

    function clear(form) {
        if (!form) {
            return;
        }

        // Limpiar el estado interno de jQuery Validation.
        if (window.jQuery && window.jQuery.validator) {
            const validator = window.jQuery(form).data("validator");

            if (validator) {
                validator.resetForm();
            }
        }

        // Limpiar los estilos de error de los campos.
        form.querySelectorAll(
            ".input-validation-error, .is-invalid"
        ).forEach(element => {
            element.classList.remove(
                "input-validation-error",
                "is-invalid"
            );

            element.removeAttribute("aria-invalid");
        });

        // Limpiar los mensajes de validación.
        form.querySelectorAll("[data-valmsg-for]").forEach(element => {
            element.textContent = "";

            element.classList.remove("field-validation-error");
            element.classList.add("field-validation-valid");
        });
    }

    // =====================
    // RESET
    // =====================

    function reset(form) {
        if (!form) {
            return;
        }

        form.reset();

        clear(form);
    }

    // =====================
    // PUBLIC API
    // =====================

    window.FormValidation = {
        clear,
        reset
    };

})();