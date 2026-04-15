function handleAction(button, url) {
    const id = $(button).data('id');
    $.post(url, { id: id }, function (response) {
        if (response.success) {
            // Logic to toggle text/icons or update counts
            if (url.includes("Like")) {
                $(button).toggleClass("btn-outline-primary btn-primary");
                $(button).text(response.isLiked ? "Unlike" : "Like");
            } else {
                alert(response.message); // For Report success
            }
        }
    });
}
function deleteComment(id) {
    if (confirm("Потвърждавате ли терминацията на този коментар?")) {
        // Изпращане на AJAX заявка към контролера
        fetch(`/Comments/Delete/${id}`, { method: 'POST' })
            .then(res => {
                if (res.ok) document.getElementById(`comment-${id}`).fadeOut();
                location.reload(); // За по-лесно
            });
    }
}

function reportComment(id) {
    // Тук можете да отворите модален прозорец или да пратите сигнал към базата
    alert(`Сигнал за коментар #${id} е изпратен към цензурния модул (Админ).`);
}
