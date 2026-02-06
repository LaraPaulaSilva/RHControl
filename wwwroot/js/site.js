function formatCPF(input) {
    let digits = input.value.replace(/\D/g, "");
    if (digits.length > 11) digits = digits.slice(0, 11);

    // formata visualmente
    if (digits.length > 9) {
        input.value = digits.replace(/(\d{3})(\d{3})(\d{3})(\d{2})/, "$1.$2.$3-$4");
    } else if (digits.length > 6) {
        input.value = digits.replace(/(\d{3})(\d{3})(\d{1,3})/, "$1.$2.$3");
    } else if (digits.length > 3) {
        input.value = digits.replace(/(\d{3})(\d{1,3})/, "$1.$2");
    } else {
        input.value = digits;
    }

    // atualiza o campo hidden ligado ao model COM SÓ NÚMEROS
    const hidden = document.getElementById('CPF');
    if (hidden) {
        hidden.value = digits;
    }
}
