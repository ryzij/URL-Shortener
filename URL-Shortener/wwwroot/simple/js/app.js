const links = [
    "aloegames.com/go/",
    "nl.aloegames.com/go/",
    "ru.aloegames.com/go/",
    "www.aloegames.com/go/",
    "shorturl.aloegames.com/go/",

    "aloegames.duckdns.org/go/",
    "aloegames.chickenkiller.com/go/",
    
    "g-o.404.mn/",
    "g.kfa.cl/",
    "go.wf.md/",
    "g-o.duckdns.org/"
];

const linksTable = document.getElementById("linksTable");
const statusEl = document.getElementById("status");
const createUrlForm = document.getElementById("createUrlForm");

createUrlForm.addEventListener("submit", async (event) => {
    event.preventDefault();

    const data = Object.fromEntries(new FormData(createUrlForm).entries());
    if (data.expirationDateTime === '')
        data.expirationDateTime = null;
    if (data.clickLimit === '' || data.clickLimit == null)
        data.clickLimit = 0;

    try {
        const response = await fetch("/api/ShortUrl", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(data)
        });

        if (!response.ok) {
            if (response.status === 401) {
                window.location.href = "/simple/login.html";
                return;
            }

            throw new Error(`HTTP error: ${response.status}`);
        }

        if (statusEl) statusEl.textContent = "Success!"
        linksTable.innerHTML = "<tr>Your links:</tr>";

        const shortUrl = await response.json();
        for (let i = 0; i < links.length; i++) {
            addLink(links[i] + shortUrl.shortCode);
            if (shortUrl.urlName && shortUrl.urlName !== "")
                addLink(`${links[i]}${shortUrl.userName}/${shortUrl.urlName}`);
        }
    } catch (error) {
        linksTable.innerHTML = "";
        console.error(error);
        if (statusEl) statusEl.textContent = error.message;
    }

    createUrlForm.reset();
});

function addLink(link) {
    const fullLink = "https://" + link;
    const a = document.createElement("a");
    a.href = fullLink;
    a.target = "_blank";
    a.textContent = link;

    const tdLink = document.createElement("td");
    tdLink.append(a);
    const tr = document.createElement("tr");
    tr.append(tdLink);

    const btn = document.createElement("button");
    btn.textContent = "Copy";
    btn.addEventListener("click", () => {
        navigator.clipboard.writeText(fullLink)
    });

    const tdBtn = document.createElement("td");
    tdBtn.append(btn);
    tr.append(tdBtn);
    linksTable.append(tr);
}