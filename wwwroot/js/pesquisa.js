$(function () {
    var timer;
    var $input = $('#inputPesquisa');
    var $lista = $('#sugestoesPesquisa');

    $input.on('input', function () {
        clearTimeout(timer);
        var termo = $(this).val().trim();

        if (termo.length < 2) {
            $lista.hide().empty();
            return;
        }

        timer = setTimeout(function () {
            $.getJSON('/Livros/PesquisaRapida', { termo: termo }, function (data) {
                $lista.empty();
                if (data.length === 0) {
                    $lista.hide();
                    return;
                }
                $.each(data, function (_, livro) {
                    var capa = livro.capaUrl
                        ? '<img src="' + livro.capaUrl + '" width="32" height="40" style="object-fit:cover" class="me-2 rounded" />'
                        : '<i class="bi bi-book me-2 text-secondary"></i>';
                    $lista.append(
                        '<li class="list-group-item list-group-item-action d-flex align-items-center py-2">' +
                        '<a href="/Livros/Detalhes/' + livro.id + '" class="d-flex align-items-center text-decoration-none text-dark w-100">' +
                        capa +
                        '<span><strong>' + livro.titulo + '</strong><br><small class="text-muted">' + livro.autor + '</small></span>' +
                        '</a></li>'
                    );
                });
                $lista.show();
            });
        }, 300);
    });

    $(document).on('click', function (e) {
        if (!$(e.target).closest('#inputPesquisa, #sugestoesPesquisa').length) {
            $lista.hide();
        }
    });
});
