(function (root) {
  const digits = v => String(v || '').replace(/\D/g, '');

  const BRANDS = [
    { name: 'American Express', re: /^3[47]/, len: [15], cvv: 4 },
    { name: 'Visa', re: /^4/, len: [13, 16, 19], cvv: 3 },
    { name: 'Mastercard', re: /^(5[1-5]|222[1-9]|22[3-9]|2[3-6]|27[01]|2720)/, len: [16], cvv: 3 },
    { name: 'Discover', re: /^(6011|65|64[4-9])/, len: [16, 19], cvv: 3 },
    { name: 'UnionPay', re: /^62/, len: [16, 17, 18, 19], cvv: 3 }
  ];
  const brandOf = v => BRANDS.find(b => b.re.test(digits(v)));

  function formatCard(v) {
    const b = brandOf(v);
    const d = digits(v).slice(0, b ? Math.max(...b.len) : 19);
    if (b && b.name === 'American Express')
      return [d.slice(0, 4), d.slice(4, 10), d.slice(10)].filter(Boolean).join(' ');
    return (d.match(/.{1,4}/g) || []).join(' ');
  }

  function luhn(v) {
    const d = digits(v);
    let sum = 0;
    for (let i = 0; i < d.length; i++) {
      let n = +d[d.length - 1 - i];
      if (i % 2) { n *= 2; if (n > 9) n -= 9; }
      sum += n;
    }
    return d.length > 0 && sum % 10 === 0;
  }

  function validCard(v) {
    const d = digits(v), b = brandOf(d);
    return !!b && b.len.includes(d.length) && !/^(\d)\1+$/.test(d) && luhn(d);
  }

  function formatExpiry(v, deleting) {
    let d = digits(v);
    if (/^\d{1,2}\s*\/\s*20\d\d$/.test(String(v).trim())) d = d.slice(0, -4) + d.slice(-2);
    if (/^\d\//.test(v)) d = '0' + d;
    if (d.length === 1 && d > '1') d = '0' + d;
    d = d.slice(0, 4);
    if (d.length > 2 || (d.length === 2 && !deleting)) return d.slice(0, 2) + '/' + d.slice(2);
    return d;
  }

  function validExpiry(v, now = new Date()) {
    const m = /^(0[1-9]|1[0-2])\/(\d{2})$/.exec(v);
    if (!m) return false;
    const diff = (2000 + +m[2] - now.getFullYear()) * 12 + (+m[1] - 1 - now.getMonth());
    return diff >= 0 && diff <= 240;
  }

  const validCvv = (v, card) => {
    const b = brandOf(card);
    return new RegExp('^\\d{' + (b ? b.cvv : 3) + '}$').test(v);
  };
  const validName = v => /^(?=.{2,60}$)\p{L}[\p{L}\p{M} .'-]*$/u.test(String(v).trim());
  const validEmail = v => /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/.test(String(v).trim());

  const api = { formatCard, formatExpiry, luhn, validCard, validExpiry, validCvv, validName, validEmail, brandOf };
  if (typeof module !== 'undefined') { module.exports = api; return; }

  const $ = root.jQuery;
  $(function () {
    const byId = id => document.getElementById(id);
    const card = byId('Input_CardNumber'), exp = byId('Input_Expiry'), cvv = byId('Input_SecurityCode');
    const form = card.form, $form = $(form);

    // Formatting listeners; cursor stays at the same digit
    card.addEventListener('input', () => {
      const before = digits(card.value.slice(0, card.selectionStart)).length;
      card.value = formatCard(card.value);
      let pos = 0, seen = 0;
      while (pos < card.value.length && seen < before) if (/\d/.test(card.value[pos++])) seen++;
      card.setSelectionRange(pos, pos);
      const b = brandOf(card.value);
      byId('cardBrand').textContent = b ? b.name : '';
      cvv.maxLength = b ? b.cvv : 4;
      if (cvv.value) $(cvv).valid();
    });
    exp.addEventListener('input', e => {
      exp.value = formatExpiry(exp.value, (e.inputType || '').startsWith('delete'));
    });
    cvv.addEventListener('input', () => { cvv.value = digits(cvv.value); });

    function rule(id, name, test, message) {
      $.validator.addMethod(name, function (value, el) { return this.optional(el) || test(value); }, message);
      $('#' + id).rules('add', { required: true, [name]: true, messages: { required: 'This field is required.' } });
    }
    rule('Input_Name', 'personName', validName, 'Enter a valid name (letters only, at least 2).');
    rule('Input_CardholderName', 'holderName', validName, 'Enter the name as shown on the card.');
    rule('Input_Email', 'fullEmail', validEmail, 'Enter a valid email, e.g. name@example.com.');
    rule('Input_CardNumber', 'cardNo', validCard, 'Card number is invalid or incomplete.');
    rule('Input_Expiry', 'expiry', v => validExpiry(v), 'Enter a valid, unexpired date (MM/YY).');
    rule('Input_SecurityCode', 'cvv', v => validCvv(v, card.value), 'Check the security code (Amex: 4 digits, others: 3).');
    $('#Input_CardType').rules('add', { required: true, messages: { required: 'Select credit or debit.' } });

    document.querySelectorAll('[data-amount]').forEach(btn =>
      btn.addEventListener('click', () => setTimeout(() => $('#customAmount').valid())));

    // Block double submit
    $form.on('submit', () => {
      if ($form.valid()) form.querySelector('[type=submit]').disabled = true;
    });
  });
})(this);