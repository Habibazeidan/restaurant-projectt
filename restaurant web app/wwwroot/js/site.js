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

  const cartItemsBox = document.querySelector("[data-cart-items]");
  const cartTotal = document.querySelector("[data-cart-total]");
  const cartCount = document.querySelector("[data-cart-count]");
  const cartMessage = document.querySelector("[data-cart-message]");
  const checkoutButton = document.querySelector("[data-cart-checkout]");
  const addressSelect = document.querySelector("[data-cart-address-id]");
  const newAddressInput = document.querySelector("[data-cart-new-address]");
  const anonymousNameInput = document.querySelector("[data-cart-anonymous-name]");
  const anonymousEmailInput = document.querySelector("[data-cart-anonymous-email]");
  const anonymousPhoneInput = document.querySelector("[data-cart-anonymous-phone]");
  const anonymousAddressInput = document.querySelector("[data-cart-anonymous-address]");
  const notesInput = document.querySelector("[data-cart-notes]");
  const cartCanvas = document.getElementById("cartOffcanvas");

  const showCartMessage = (message, isError = false) => {
    if (!cartMessage) {
      return;
    }

    cartMessage.textContent = message;
    cartMessage.classList.toggle("text-danger", isError);
    cartMessage.classList.toggle("text-muted", !isError);
  };

  const getJson = async (response) => {
    try {
      return await response.json();
    } catch {
      return {};
    }
  };

  const goToLoginIfNeeded = async (response) => {
    if (response.status !== 401) {
      return false;
    }

    const data = await getJson(response);
    window.location.href = data.loginUrl || "/Account/Login";
    return true;
  };

  const renderCart = (cart) => {
    if (!cartItemsBox || !cartTotal || !cartCount) {
      return;
    }

    const items = cart.items || [];
    const totalQuantity = items.reduce((sum, item) => sum + item.quantity, 0);

    cartItemsBox.replaceChildren();
    cartCount.textContent = totalQuantity;
    cartTotal.textContent = Number(cart.totalPrice || 0).toFixed(2);

    if (items.length === 0) {
      const empty = document.createElement("p");
      empty.className = "text-muted mb-0";
      empty.textContent = "Cart is empty.";
      cartItemsBox.appendChild(empty);
      return;
    }

    items.forEach((item) => {
      const row = document.createElement("div");
      row.className = "cart-item";

      if (item.imageUrl) {
        const image = document.createElement("img");
        image.src = item.imageUrl;
        image.alt = item.name;
        row.appendChild(image);
      } else {
        const imageBox = document.createElement("div");
        imageBox.className = "cart-item-empty-image";
        row.appendChild(imageBox);
      }

      const info = document.createElement("div");

      const title = document.createElement("span");
      title.className = "cart-item-title";
      title.textContent = `${item.name} * ${item.quantity}`;

      const price = document.createElement("small");
      price.className = "text-muted";
      price.textContent = Number(item.price).toFixed(2);

      if (item.quantity > 1) {
        price.textContent += ` each, total ${Number(item.totalPrice).toFixed(2)}`;
      }

      info.appendChild(title);
      info.appendChild(price);

      const removeButton = document.createElement("button");
      removeButton.type = "button";
      removeButton.className = "btn btn-sm btn-outline-secondary";
      removeButton.textContent = "-";
      removeButton.title = "Remove one";
      removeButton.addEventListener("click", () => removeFromCart(item.mealId));

      row.appendChild(info);
      row.appendChild(removeButton);
      cartItemsBox.appendChild(row);
    });
  };

  const loadCart = async () => {
    const response = await fetch("/api/cart");

    if (!response.ok) {
      return;
    }

    renderCart(await response.json());
  };

  const loadAddresses = async () => {
    if (!addressSelect) {
      return;
    }

    const response = await fetch("/api/cart/addresses");

    if (response.status === 401) {
      return;
    }

    if (!response.ok) {
      return;
    }

    const currentValue = addressSelect.value;
    const addresses = await response.json();
    addressSelect.replaceChildren();

    const emptyOption = document.createElement("option");
    emptyOption.value = "";
    emptyOption.textContent = "Choose address";
    addressSelect.appendChild(emptyOption);

    addresses.forEach((address) => {
      const option = document.createElement("option");
      option.value = address.id;
      option.textContent = `${address.label}: ${address.addressText}`;
      addressSelect.appendChild(option);
    });

    if (currentValue) {
      addressSelect.value = currentValue;
    }
  };

  const showCart = () => {
    if (!cartCanvas) {
      return;
    }

    bootstrap.Offcanvas.getOrCreateInstance(cartCanvas).show();
  };

  const addToCart = async (mealId) => {
    const response = await fetch(`/api/cart/add/${mealId}`, {
      method: "POST"
    });

    const data = await getJson(response);

    if (!response.ok) {
      showCartMessage(data.message || "Could not add meal.", true);
      showCart();
      return;
    }

    renderCart(data);
    showCartMessage("Meal added.");
    showCart();
  };

  const removeFromCart = async (mealId) => {
    const response = await fetch(`/api/cart/remove/${mealId}`, {
      method: "POST"
    });

    if (response.ok) {
      renderCart(await response.json());
    }
  };

  const checkout = async () => {
    const response = await fetch("/api/cart/checkout", {
      method: "POST",
      headers: {
        "Content-Type": "application/json"
      },
      body: JSON.stringify({
        addressId: addressSelect?.value ? Number(addressSelect.value) : null,
        newAddress: newAddressInput?.value || "",
        anonymousName: anonymousNameInput?.value || "",
        anonymousEmail: anonymousEmailInput?.value || "",
        anonymousPhone: anonymousPhoneInput?.value || "",
        anonymousAddress: anonymousAddressInput?.value || "",
        notes: notesInput?.value || ""
      })
    });

    if (await goToLoginIfNeeded(response)) {
      return;
    }

    const data = await getJson(response);

    if (!response.ok) {
      showCartMessage(data.message || "Checkout failed.", true);
      return;
    }

    if (newAddressInput) {
      newAddressInput.value = "";
    }

    if (notesInput) {
      notesInput.value = "";
    }

    if (anonymousNameInput) {
      anonymousNameInput.value = "";
    }

    if (anonymousEmailInput) {
      anonymousEmailInput.value = "";
    }

    if (anonymousPhoneInput) {
      anonymousPhoneInput.value = "";
    }

    if (anonymousAddressInput) {
      anonymousAddressInput.value = "";
    }

    showCartMessage(`Order #${data.orderId} created.`);
    await loadCart();
    await loadAddresses();
  };

  checkoutButton?.addEventListener("click", checkout);
  cartCanvas?.addEventListener("show.bs.offcanvas", () => {
    loadCart();
    loadAddresses();
  });
  window.restaurantCart = {
    add: addToCart,
    load: loadCart
  };

  loadCart();
  loadAddresses();
});
