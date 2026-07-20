// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

document.addEventListener("DOMContentLoaded", () => {
  document.querySelectorAll("[data-ingredient-picker]").forEach((picker) => {
    const addButton = picker.querySelector("[data-ingredient-add]");
    const dropdown = picker.querySelector("[data-ingredient-dropdown]");
    const searchInput = picker.querySelector("[data-ingredient-search]");
    const noResults = picker.querySelector("[data-ingredient-no-results]");
    const allSelected = picker.querySelector("[data-ingredient-all-selected]");
    const emptySelectedMessage = picker.querySelector("[data-selected-ingredients-empty]");
    const options = Array.from(picker.querySelectorAll("[data-ingredient-option]"));

    if (!addButton || !dropdown || !searchInput) {
      return;
    }

    const getRow = (ingredientId) =>
      picker.querySelector(`[data-ingredient-row][data-ingredient-id="${ingredientId}"]`);

    const refreshEmptyState = () => {
      const selectedRows = picker.querySelectorAll("[data-ingredient-row]:not(.d-none)");
      emptySelectedMessage?.classList.toggle("d-none", selectedRows.length > 0);
    };

    const refreshOptions = () => {
      const searchText = searchInput.value.trim().toLowerCase();
      let visibleCount = 0;
      let availableCount = 0;

      options.forEach((option) => {
        const isSelected = option.disabled;
        const matchesSearch = option.dataset.searchText?.includes(searchText) ?? false;
        const shouldShow = !isSelected && matchesSearch;

        if (!isSelected) {
          availableCount += 1;
        }

        option.classList.toggle("d-none", !shouldShow);

        if (shouldShow) {
          visibleCount += 1;
        }
      });

      allSelected?.classList.toggle("d-none", availableCount > 0);
      noResults?.classList.toggle("d-none", availableCount === 0 || visibleCount > 0);
    };

    const setIngredientSelected = (ingredientId, isSelected) => {
      const row = getRow(ingredientId);
      const option = picker.querySelector(`[data-ingredient-option][data-ingredient-id="${ingredientId}"]`);
      const selectedInput = row?.querySelector("[data-ingredient-selected]");
      const quantityInput = row?.querySelector("[data-ingredient-quantity]");
      const quantityWrap = row?.querySelector("[data-ingredient-quantity-wrap]");

      if (!row || !option || !selectedInput || !quantityInput || !quantityWrap) {
        return;
      }

      row.classList.toggle("d-none", !isSelected);
      quantityWrap.classList.toggle("d-none", !isSelected);
      selectedInput.value = isSelected ? "true" : "false";
      quantityInput.disabled = !isSelected;
      quantityInput.required = isSelected;
      option.disabled = isSelected;
      option.classList.toggle("d-none", isSelected);

      if (!isSelected) {
        quantityInput.value = "";
      } else {
        quantityInput.focus();
      }

      refreshEmptyState();
      refreshOptions();
    };

    addButton.addEventListener("click", () => {
      dropdown.classList.toggle("d-none");

      if (!dropdown.classList.contains("d-none")) {
        searchInput.value = "";
        refreshOptions();
        searchInput.focus();
      }
    });

    searchInput.addEventListener("input", refreshOptions);

    options.forEach((option) => {
      option.addEventListener("click", () => {
        setIngredientSelected(option.dataset.ingredientId, true);
        dropdown.classList.add("d-none");
      });
    });

    picker.querySelectorAll("[data-ingredient-remove]").forEach((button) => {
      button.addEventListener("click", () => {
        const row = button.closest("[data-ingredient-row]");
        setIngredientSelected(row?.dataset.ingredientId, false);
      });
    });

    document.addEventListener("click", (event) => {
      if (!picker.contains(event.target)) {
        dropdown.classList.add("d-none");
      }
    });

    refreshEmptyState();
    refreshOptions();
  });

  document.querySelectorAll("[data-meal-form]").forEach((form) => {
    const requiredMessage = form.dataset.mealRequiredMessage;
    const imageRequiredMessage = form.dataset.mealImageMessage;
    const categoryRequiredMessage = form.dataset.mealCategoryMessage;
    const ingredientRequiredMessage = form.dataset.mealIngredientMessage;

    const setFieldMessage = (fieldName, message) => {
      const messageContainer = form.querySelector(`[data-valmsg-for='${fieldName}']`);

      if (!messageContainer || !message) {
        return;
      }

      messageContainer.textContent = message;
      messageContainer.classList.remove("field-validation-valid");
      messageContainer.classList.add("field-validation-error");
    };

    const clearFieldMessage = (fieldName) => {
      const messageContainer = form.querySelector(`[data-valmsg-for='${fieldName}']`);

      if (!messageContainer) {
        return;
      }

      messageContainer.textContent = "";
      messageContainer.classList.remove("field-validation-error");
      messageContainer.classList.add("field-validation-valid");
    };

    const showMealFormMessage = () => {
      const summary = form.querySelector("[data-valmsg-summary='true']");
      const summaryList = summary?.querySelector("ul");

      if (!summary || !summaryList || !requiredMessage) {
        return;
      }

      summaryList.replaceChildren();

      const messageItem = document.createElement("li");
      messageItem.textContent = requiredMessage;
      summaryList.appendChild(messageItem);

      summary.classList.remove("validation-summary-valid");
      summary.classList.add("validation-summary-errors");
      summary.scrollIntoView({ behavior: "smooth", block: "nearest" });
    };

    form.addEventListener("submit", (event) => {
      const nameInput = form.querySelector("[name='Name']");
      const priceInput = form.querySelector("[name='Price']");
      const imageInput = form.querySelector("[name='ImageFile']");
      const existingImageInput = form.querySelector("[name='ExistingImageUrl']");
      const removeImageInput = form.querySelector("[name='RemoveImage']");
      const firstCategoryInput = form.querySelector("[name='SelectedCategoryIds']");
      const selectedCategoryInput = form.querySelector("[name='SelectedCategoryIds']:checked");
      const addIngredientButton = form.querySelector("[data-ingredient-add]");
      const hasSelectedIngredient = Array.from(form.querySelectorAll("[data-ingredient-selected]"))
        .some((input) => input.value === "true");
      const priceText = priceInput?.value.trim() ?? "";
      const price = Number(priceText.replace(",", "."));
      const hasName = (nameInput?.value.trim().length ?? 0) > 0;
      const hasPrice = priceText.length > 0 && Number.isFinite(price) && price > 0;
      const hasUploadedImage = (imageInput?.files?.length ?? 0) > 0 || (imageInput?.value.trim().length ?? 0) > 0;
      const keepsExistingImage = (existingImageInput?.value.trim().length ?? 0) > 0 && !removeImageInput?.checked;
      const hasImage = hasUploadedImage || keepsExistingImage;

      clearFieldMessage("ImageFile");
      clearFieldMessage("SelectedCategoryIds");
      clearFieldMessage("Ingredients");

      if (hasName && hasPrice && hasImage && selectedCategoryInput && hasSelectedIngredient) {
        return;
      }

      event.preventDefault();
      event.stopPropagation();
      showMealFormMessage();

      if (!hasImage) {
        setFieldMessage("ImageFile", imageRequiredMessage);
      }

      if (!selectedCategoryInput) {
        setFieldMessage("SelectedCategoryIds", categoryRequiredMessage);
      }

      if (!hasSelectedIngredient) {
        setFieldMessage("Ingredients", ingredientRequiredMessage);
      }

      const firstInvalidInput = !hasName
        ? nameInput
        : !hasPrice
          ? priceInput
          : !hasImage
            ? imageInput
            : !selectedCategoryInput
              ? firstCategoryInput
              : addIngredientButton;

      firstInvalidInput?.focus();
    });
  });
});
