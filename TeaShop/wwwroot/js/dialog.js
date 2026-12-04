function confirmDelete(message) {
  let dialog = document.getElementById("deleteDialog");

  document.getElementById("deleteMessage").textContent = message;

  dialog.returnValue = "";
  dialog.showModal();

  return new Promise((resolve) => {
    dialog.addEventListener(
      "close",
      () => {
        resolve(dialog.returnValue === "delete");
      },
      { once: true },
    );
  });
}

let forms = document.querySelectorAll(".delete-form");

for (let form of forms) {
  form.addEventListener("submit", async (event) => {
    event.preventDefault();

    let confirmed = await confirmDelete(
      "Are you sure you want to delete this item?",
    );

    if (!confirmed) {
      return;
    }

    form.submit();
  });
}
