const products = [
  { id: 1, name: "آیفون ۱۵ پرو مکس", price: 68900000, old: 73500000, image: "assets/images/iphone.jpg", label: "پرفروش", spec: "۲۵۶ گیگابایت · تیتانیوم طبیعی" },
  { id: 2, name: "سامسونگ Galaxy S24 Ultra", price: 57900000, old: 62500000, image: "assets/images/phone-blue.jpg", label: "جدید", spec: "۲۵۶ گیگابایت · مشکی" },
  { id: 3, name: "گوگل Pixel 9 Pro", price: 49800000, old: 0, image: "assets/images/phone-hand.jpg", label: "محبوب", spec: "۱۲۸ گیگابایت · Obsidian" },
  { id: 4, name: "شیائومی 14 Ultra", price: 42900000, old: 45900000, image: "assets/images/phone-camera.jpg", label: "پیشنهاد ویژه", spec: "۵۱۲ گیگابایت · سفید" },
  { id: 5, name: "سامسونگ Galaxy Z Flip 6", price: 46900000, old: 0, image: "assets/images/phone-fold.jpg", label: "تازه رسیده", spec: "۲۵۶ گیگابایت · آبی" },
  { id: 6, name: "آیفون ۱۳", price: 37900000, old: 40900000, image: "assets/images/phone-white.jpg", label: "ارزش خرید", spec: "۱۲۸ گیگابایت · سفید" },
  { id: 7, name: "آیفون ۱۵", price: 52900000, old: 0, image: "assets/images/phone-hero.jpg", label: "محبوب", spec: "۱۲۸ گیگابایت · آبی" }
];

const icon = name => `<svg class="svg-icon" aria-hidden="true"><use href="assets/icons.svg#${name}"></use></svg>`;
const escapeHtml = value => value.replace(/[&<>"']/g, char => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#039;" }[char]));
const toman = value => `${new Intl.NumberFormat("fa-IR").format(value)} تومان`;
const normalizeDigits = value => String(value).replace(/[۰-۹]/g, digit => String("۰۱۲۳۴۵۶۷۸۹".indexOf(digit)));
const getCart = () => JSON.parse(localStorage.getItem("nava-cart") || "[]");
const saveCart = cart => { localStorage.setItem("nava-cart", JSON.stringify(cart)); updateCartBadge(); };

function updateCartBadge() {
  const count = getCart().reduce((sum, item) => sum + item.qty, 0);
  document.querySelectorAll("[data-cart-count]").forEach(el => el.textContent = count);
}

function addToCart(id, qty = 1) {
  const cart = getCart();
  const item = cart.find(x => x.id === id);
  if (item) item.qty += qty;
  else cart.push({ id, qty });
  saveCart(cart);
  showToast("محصول به سبد خرید اضافه شد");
}

function showToast(message) {
  let toast = document.querySelector(".toast");
  if (!toast) { toast = document.createElement("div"); toast.className = "toast"; document.body.appendChild(toast); }
  toast.textContent = message;
  toast.classList.add("show");
  setTimeout(() => toast.classList.remove("show"), 2400);
}

function productCard(product) {
  return `<article class="simple-product-card reveal">
    <a href="product.html?id=${product.id}" class="simple-product-image">
      <span class="label">${product.label}</span><button class="heart" aria-label="افزودن به علاقه‌مندی" data-like="${product.id}">${icon("heart")}</button>
      <img src="${product.image}" alt="${product.name}">
    </a>
    <div class="simple-product-info"><div><h3><a href="product.html?id=${product.id}">${product.name}</a></h3><small>${product.spec || ""}</small></div>
      <strong>${toman(product.price)}</strong>
      <a class="simple-add" href="product.html?id=${product.id}">مشاهده ${icon("arrow-left")}</a>
    </div>
  </article>`;
}

function renderProducts(target = "[data-products]", list = products) {
  const element = document.querySelector(target);
  if (element) element.innerHTML = list.length ? list.map(productCard).join("") : `<div class="search-empty">گوشی‌ای با این مشخصات پیدا نشد.<br><small>نام برند یا مدل دیگری را امتحان کنید.</small></div>`;
}

function renderCart() {
  const target = document.querySelector("[data-cart-items]");
  if (!target) return;
  const cart = getCart();
  document.querySelectorAll("[data-checkout]").forEach(button => {
    button.classList.toggle("is-disabled", !cart.length);
    button.toggleAttribute("aria-disabled", !cart.length);
  });
  if (!cart.length) {
    target.innerHTML = `<div class="empty-state"><div style="font-size:42px;margin-bottom:12px">${icon("cart")}</div><p>سبد خرید شما هنوز خالی است.</p><a class="btn btn-primary" href="products.html">دیدن محصولات</a></div>`;
    document.querySelectorAll("[data-subtotal]").forEach(el => el.textContent = toman(0));
    return;
  }
  target.innerHTML = cart.map(item => {
    const p = products.find(x => x.id === item.id);
    return `<div class="cart-item"><img src="${p.image}" alt="${p.name}"><div class="cart-item-main"><h3>${p.name}</h3><span class="price">${toman(p.price)}</span><button class="remove" data-remove="${p.id}">حذف از سبد</button></div><div class="quantity"><button data-minus="${p.id}" aria-label="کاهش تعداد">${icon("minus")}</button><span>${item.qty}</span><button data-plus="${p.id}" aria-label="افزایش تعداد">${icon("plus")}</button></div><strong>${toman(p.price * item.qty)}</strong></div>`;
  }).join("");
  const subtotal = cart.reduce((sum, item) => sum + products.find(p => p.id === item.id).price * item.qty, 0);
  document.querySelectorAll("[data-subtotal]").forEach(el => el.textContent = toman(subtotal));
}

function initDetail() {
  const id = Number(new URLSearchParams(location.search).get("id")) || 1;
  const p = products.find(item => item.id === id);
  if (!p) {
    location.replace("unavailable.html");
    return;
  }
  document.querySelectorAll("[data-product-name]").forEach(el => el.textContent = p.name);
  document.querySelectorAll("[data-product-price]").forEach(el => el.textContent = toman(p.price));
  const main = document.querySelector("[data-detail-image]");
  if (main) main.src = p.image;
  document.querySelectorAll("[data-detail-add]").forEach(btn => btn.addEventListener("click", () => addToCart(p.id, Number(document.querySelector("[data-qty]")?.textContent || 1))));
}

document.addEventListener("click", event => {
  const like = event.target.closest("[data-like]");
  if (like) {
    event.preventDefault();
    const id = Number(like.dataset.like);
    const favorites = JSON.parse(localStorage.getItem("nava-favorites") || "[]");
    const isLiked = favorites.includes(id);
    localStorage.setItem("nava-favorites", JSON.stringify(isLiked ? favorites.filter(item => item !== id) : [...favorites, id]));
    like.classList.toggle("is-liked", !isLiked);
    like.innerHTML = icon("heart");
    showToast(!isLiked ? "به علاقه‌مندی‌ها اضافه شد" : "از علاقه‌مندی‌ها حذف شد");
  }
  const add = event.target.closest("[data-add]");
  if (add) { event.preventDefault(); addToCart(Number(add.dataset.add)); }
  const remove = event.target.closest("[data-remove]");
  if (remove) { saveCart(getCart().filter(item => item.id !== Number(remove.dataset.remove))); renderCart(); }
  const plus = event.target.closest("[data-plus]"), minus = event.target.closest("[data-minus]");
  if (plus || minus) { const id = Number((plus || minus).dataset[plus ? "plus" : "minus"]); const cart = getCart(); const item = cart.find(x => x.id === id); item.qty += plus ? 1 : -1; saveCart(item.qty > 0 ? cart : cart.filter(x => x.id !== id)); renderCart(); }
  const qtyButton = event.target.closest("[data-qty-action]");
  if (qtyButton) { const el = document.querySelector("[data-qty]"); el.textContent = Math.max(1, Number(el.textContent) + Number(qtyButton.dataset.qtyAction)); }
});

function initAuth() {
  const panel = document.querySelector(".auth-panel");
  if (!panel) return;
  let mode = "login";
  let method = "otp";
  let timer;
  const $ = selector => document.querySelector(selector);
  const $$ = selector => document.querySelectorAll(selector);
  const show = name => $$("[data-form]").forEach(form => { form.hidden = form.dataset.form !== name; });
  const notice = text => { const message = $("[data-auth-message]"); message.textContent = text; message.classList.add("show"); };
  const update = () => {
    $("[data-auth-title]").textContent = mode === "login" ? "ورود به حساب" : "ساخت حساب کاربری";
    $("[data-auth-subtitle]").textContent = mode === "login" ? "برای ادامه، اطلاعات خود را وارد کنید." : "در نوا عضو شوید و خریدی راحت‌تر داشته باشید.";
    $$("[data-auth-tab]").forEach(tab => tab.classList.toggle("active", tab.dataset.authTab === mode));
    $$("[data-auth-method]").forEach(button => { button.hidden = mode === "register"; button.classList.toggle("active", button.dataset.authMethod === method); });
    show(mode === "register" ? "register" : method);
    $("[data-switch-text]").innerHTML = mode === "login"
      ? 'حساب کاربری ندارید؟ <button type="button" data-switch="register">ثبت‌نام کنید</button>'
      : 'قبلاً حساب ساخته‌اید؟ <button type="button" data-switch="login">وارد شوید</button>';
  };
  const startTimer = () => {
    clearInterval(timer);
    let seconds = 120;
    const countdown = $("[data-countdown]");
    const resend = $("[data-resend]");
    resend.disabled = true;
    timer = setInterval(() => {
      seconds -= 1;
      countdown.textContent = `${String(Math.floor(seconds / 60)).padStart(2, "۰")}:${String(seconds % 60).padStart(2, "۰")}`;
      if (seconds <= 0) { clearInterval(timer); resend.disabled = false; }
    }, 1000);
  };
  $$("[data-auth-tab]").forEach(tab => tab.addEventListener("click", () => { mode = tab.dataset.authTab; method = "otp"; update(); }));
  $$("[data-auth-method]").forEach(button => button.addEventListener("click", () => { method = button.dataset.authMethod; update(); }));
  panel.addEventListener("click", event => {
    const switchButton = event.target.closest("[data-switch]");
    if (switchButton) { mode = switchButton.dataset.switch; method = "otp"; update(); }
    if (event.target.matches("[data-forgot]")) { method = "otp"; update(); notice("برای بازیابی رمز، کد یکبارمصرف برای شما ارسال می‌شود."); }
    if (event.target.matches("[data-back]")) { update(); }
    if (event.target.matches("[data-resend]")) { notice("کد جدید برای شما ارسال شد."); startTimer(); }
  });
  $("[data-form=otp]")?.addEventListener("submit", event => {
    event.preventDefault();
    $("[data-phone]").textContent = event.target.querySelector("input").value;
    show("verify"); $(".otp-boxes input").focus(); startTimer(); notice("کد تأیید با موفقیت ارسال شد.");
  });
  $("[data-form=verify]")?.addEventListener("submit", event => {
    event.preventDefault();
    const code = [...$$(".otp-boxes input")].map(input => normalizeDigits(input.value)).join("");
    if (code !== "1234") return notice("کد واردشده صحیح نیست. برای تست از ۱۲۳۴ استفاده کنید.");
    notice("ورود با موفقیت انجام شد؛ خوش آمدید 🌿"); show("otp"); $("[data-switch-text]").hidden = true;
    setTimeout(() => { location.href = "customer.html"; }, 700);
  });
  $$(".otp-boxes input").forEach((input, index, inputs) => input.addEventListener("input", () => {
    input.value = normalizeDigits(input.value).replace(/[^0-9]/g, "");
    if (input.value && inputs[index + 1]) inputs[index + 1].focus();
  }));
  $("[data-form=password]")?.addEventListener("submit", event => { event.preventDefault(); notice("ورود با رمز ثابت با موفقیت انجام شد؛ خوش آمدید 🌿"); setTimeout(() => { location.href = "customer.html"; }, 700); });
  $("[data-form=register]")?.addEventListener("submit", event => { event.preventDefault(); notice("حساب کاربری شما با موفقیت ساخته شد؛ خوش آمدید 🌿"); setTimeout(() => { location.href = "customer.html"; }, 700); });
  update();
}

document.addEventListener("DOMContentLoaded", () => {
  updateCartBadge(); renderProducts(); renderCart(); initDetail(); initAuth();
  const observer = new IntersectionObserver(entries => entries.forEach(entry => entry.isIntersecting && entry.target.classList.add("visible")), { threshold: .08 });
  document.querySelectorAll(".reveal").forEach(el => observer.observe(el));
  document.querySelectorAll("[data-newsletter]").forEach(form => form.addEventListener("submit", e => { e.preventDefault(); showToast("عضویت شما با موفقیت انجام شد"); form.reset(); }));
  const searchInput = document.querySelector("[data-search-input]");
  const clearSearch = document.querySelector("[data-clear-search]");
  searchInput?.addEventListener("input", () => {
    const query = searchInput.value.trim().toLowerCase();
    renderProducts("[data-products]", products.filter(product => `${product.name} ${product.spec}`.toLowerCase().includes(query)));
  });
  clearSearch?.addEventListener("click", () => {
    if (!searchInput) return;
    searchInput.value = "";
    renderProducts("[data-products]");
    searchInput.focus();
  });
  const sortSelect = document.querySelector("[data-sort]");
  const filterInputs = [...document.querySelectorAll("[data-filter]")];
  const filterProducts = () => {
    const selectedBrands = filterInputs.filter(input => input.checked && input.dataset.filter).map(input => input.dataset.filter);
    const selectedPrices = filterInputs.filter(input => input.checked && input.dataset.price).map(input => input.dataset.price);
    const selectedMemory = filterInputs.filter(input => input.checked && input.dataset.memory).map(input => input.dataset.memory);
    const filtered = products.filter(product => {
      const text = product.name.toLowerCase();
      const brandMatch = !selectedBrands.length || selectedBrands.some(brand => text.includes(brand === "apple" ? "آیفون" : brand === "samsung" ? "سامسونگ" : brand === "xiaomi" ? "شیائومی" : "گوگل"));
      const priceMatch = !selectedPrices.length || selectedPrices.some(range => range === "under-40" ? product.price < 40000000 : range === "40-60" ? product.price <= 60000000 : product.price > 60000000);
      const memoryMatch = !selectedMemory.length || selectedMemory.some(memory => product.spec.includes(memory));
      return brandMatch && priceMatch && memoryMatch;
    });
    renderProducts("[data-products]", filtered);
    const count = document.querySelector(".result-count b");
    if (count) count.textContent = new Intl.NumberFormat("fa-IR").format(filtered.length);
  };
  filterInputs.forEach(input => input.addEventListener("change", filterProducts));
  sortSelect?.addEventListener("change", () => {
    const sorted = [...products].sort((a, b) => sortSelect.value === "cheap" ? a.price - b.price : sortSelect.value === "expensive" ? b.price - a.price : sortSelect.value === "newest" ? b.id - a.id : a.id - b.id);
    renderProducts("[data-products]", sorted);
  });
  document.querySelector(".filter-heading button")?.addEventListener("click", () => {
    filterInputs.forEach(input => { input.checked = false; });
    filterProducts();
  });
  const checkoutForm = document.querySelector("[data-checkout-form], .checkout-grid form");
  checkoutForm?.removeAttribute("onsubmit");
  checkoutForm?.addEventListener("submit", event => {
    event.preventDefault();
    if (!getCart().length) {
      showToast("برای ثبت سفارش، ابتدا محصولی به سبد خرید اضافه کنید");
      return;
    }
    saveCart([]);
    event.target.innerHTML = `<div class="order-success"><div class="order-success-icon">✓</div><h2>سفارش شما با موفقیت ثبت شد</h2><p>کد سفارش شما <strong>#NV-${Math.floor(10000 + Math.random() * 89999)}</strong> است. جزئیات سفارش برای شما پیامک می‌شود.</p><a class="btn btn-primary" href="customer.html#orders">پیگیری سفارش</a></div>`;
    window.scrollTo({ top: 0, behavior: "smooth" });
  });
  document.querySelectorAll("[data-review-form]").forEach(form => form.addEventListener("submit", e => {
    e.preventDefault();
    const name = form.elements.name.value.trim();
    const comment = form.elements.comment.value.trim();
    if (!name || !comment) return;
    const review = document.createElement("article");
    review.className = "review";
    review.innerHTML = `<div class="review-head"><strong>${escapeHtml(name)}</strong><span>نظر شما</span><time>همین حالا</time></div><div class="stars">${icon("star").repeat(5)}</div><p>${escapeHtml(comment)}</p>`;
    form.before(review);
    form.reset();
    showToast("نظر شما با موفقیت ثبت شد");
  }));
  document.querySelectorAll(".thumb").forEach(thumb => thumb.addEventListener("click", () => {
    const main = document.querySelector("[data-detail-image]");
    if (!main) return;
    main.src = thumb.src;
    document.querySelectorAll(".thumb").forEach(item => item.classList.remove("active"));
    thumb.classList.add("active");
  }));
  document.querySelectorAll(".mobile-toggle").forEach(toggle => toggle.addEventListener("click", () => {
    const nav = document.querySelector(".nav");
    nav?.classList.toggle("open");
  }));
  const customerNav = document.querySelector(".customer-nav");
  if (customerNav) {
    const syncCustomerTab = () => {
      const hash = location.hash || "#overview";
      customerNav.querySelectorAll("a").forEach(link => {
        const target = link.getAttribute("href");
        link.classList.toggle("active", target === hash || (!location.hash && target === "customer.html"));
      });
    };
    syncCustomerTab();
    window.addEventListener("hashchange", syncCustomerTab);
  }
});
