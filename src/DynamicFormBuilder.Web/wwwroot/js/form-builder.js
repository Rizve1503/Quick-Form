(function ($) {
    'use strict';

    // Global counter to ensure unique names for jQuery Validate
    let dynamicFieldCounter = 0;

    $(document).ready(function () {
        const form = $("#formBuilder");
        const container = $("#fieldsContainer");
        const successAlert = $("#successAlert");
        const errorAlert = $("#errorAlert");

        // ----------------------------
        // FORM VALIDATION SETUP
        // ----------------------------
        form.validate({
            rules: {
                title: {
                    required: true,
                    minlength: 3
                }
            },
            messages: {
                title: "Please enter a form title (3+ characters)."
            },
            errorElement: "span",
            errorClass: "text-danger"
        });

        // ----------------------------
        // FIELD VALIDATION INITIALIZER
        // ----------------------------
        function initializeFieldValidation($field) {
            const $label = $field.find(".field-label");
            const $option = $field.find(".field-option");
            const $required = $field.find(".field-required");

            // Ensure unique field ID
            let fieldId = $field.data("field-id");
            if (!fieldId) {
                fieldId = ++dynamicFieldCounter;
                $field.attr("data-field-id", fieldId);
            }

            // Assign name attributes if missing (required by jQuery Validate)
            if ($label.length && !$label.attr("name")) {
                $label.attr("name", "field-label-" + fieldId);
            }
            if ($option.length && !$option.attr("name")) {
                $option.attr("name", "field-option-" + fieldId);
            }
            if ($required.length && !$required.attr("name")) {
                $required.attr("name", "field-required-" + fieldId);
            }

            // Add jQuery validation rules for label
            if ($label.length) {
                $label.rules("add", {
                    required: true,
                    minlength: 2,
                    messages: {
                        required: "Field label is required",
                        minlength: "Label must be at least 2 characters"
                    }
                });
            }

            // Add jQuery validation rules for dropdown
            if ($option.length) {
                $option.rules("add", {
                    required: true,
                    messages: {
                        required: "Please select a field option"
                    }
                });
            }

            // Required checkbox determines whether option must be selected
            if ($required.length) {
                $required.on("change", function () {
                    if ($(this).is(":checked")) {
                        $option.rules("add", {
                            required: true,
                            messages: { required: "Please select a field option" }
                        });
                    } else {
                        $option.rules("remove", "required");
                    }
                    $option.valid();
                });
            }
        }

        // Apply validation to existing fields (if any)
        container.find(".dropdown-field").each(function () {
            initializeFieldValidation($(this));
        });

        // ----------------------------
        // ADD NEW FIELD
        // ----------------------------
        function addField() {
            $.get("/Forms/FieldTemplate", function (html) {
                const $field = $(html);
                container.append($field);
                initializeFieldValidation($field);
            });
        }

        // ----------------------------
        // ALERT HANDLING
        // ----------------------------
        function resetAlerts() {
            successAlert.addClass("d-none");
            errorAlert.addClass("d-none").text("");
        }

        $("#addFieldBtn").on("click", function () {
            resetAlerts();
            addField();
        });

        // ----------------------------
        // REMOVE FIELD
        // ----------------------------
        container.on("click", ".remove-field", function () {
            const $field = $(this).closest(".dropdown-field");

            // Remove validation rules before removing elements
            const $label = $field.find(".field-label");
            const $option = $field.find(".field-option");
            const $required = $field.find(".field-required");

            $label.rules("remove");
            $option.rules("remove");

            // Remove DOM
            $field.remove();
        });

        $("#resetFormBtn").on("click", function () {
            container.empty();
            addField();
            resetAlerts();
        });

        // ----------------------------
        // FORM SUBMISSION
        // ----------------------------
        form.on("submit", function (e) {
            e.preventDefault();
            resetAlerts();

            if (!form.valid()) {
                errorAlert.text("Please fix the validation errors above.").removeClass("d-none");
                return;
            }

            const title = $("#formTitle").val().toString().trim();
            const fields = [];
            let hasError = false;

            container.find(".dropdown-field").each(function () {
                const $field = $(this);
                const $fieldLabel = $field.find(".field-label");
                const $fieldOption = $field.find(".field-option");
                const $required = $field.find(".field-required");

                // Run jQuery validator checks
                if (!$fieldLabel.valid() || !$fieldOption.valid()) {
                    hasError = true;
                    $fieldLabel.addClass("border border-danger");
                    $fieldOption.addClass("border border-danger");
                    return;
                }

                const label = $fieldLabel.val().trim();
                const isRequired = $required.is(":checked");
                const selectedValue = $fieldOption.val();

                const selectedOptionId =
                    selectedValue !== null &&
                        selectedValue !== undefined &&
                        selectedValue !== ""
                        ? parseInt(selectedValue, 10)
                        : null;

                // Final server rules
                if (!label || selectedOptionId === null) {
                    hasError = true;
                    $fieldLabel.addClass("border border-danger");
                    $fieldOption.addClass("border border-danger");
                } else {
                    $fieldLabel.removeClass("border border-danger");
                    $fieldOption.removeClass("border border-danger");
                    fields.push({ label, isRequired, selectedOptionId });
                }
            });

            if (hasError) {
                errorAlert
                    .text("Each dropdown needs a valid label and a selected option.")
                    .removeClass("d-none");
                return;
            }

            if (fields.length === 0) {
                errorAlert
                    .text("Add at least one dropdown before submitting.")
                    .removeClass("d-none");
                return;
            }

            // ----------------------------
            // AJAX REQUEST
            // ----------------------------
            $.ajax({
                url: "/api/forms",
                method: "POST",
                contentType: "application/json",
                data: JSON.stringify({ title, fields }),
                success: function (response) {
                    successAlert.removeClass("d-none");
                    setTimeout(function () {
                        window.location.href = "/Forms/Preview/" + response.formId;
                    }, 1200);
                },
                error: function (xhr) {
                    let message = "Unable to save the form. Please try again.";

                    if (xhr.responseJSON) {
                        const errors = xhr.responseJSON.errors;
                        if (errors) {
                            message = Object.values(errors)
                                .flat()
                                .join(" ");
                        } else if (xhr.responseJSON.title) {
                            message = xhr.responseJSON.title;
                        }
                    }

                    errorAlert.text(message).removeClass("d-none");
                }
            });
        });
    }); // End document.ready

})(jQuery);
