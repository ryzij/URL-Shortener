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

        const status = document.getElementById("status");
        const linksList = document.getElementById("linksList");
        status.textContent = "Success! Your links:"

        const shortUrl = await response.json();
        linksList.innerHTML = `
            <li>https://aloegames.com/go/${shortUrl.shortCode}</li>
            <li>https://nl.aloegames.com/go/${shortUrl.shortCode}</li>
            <!--<li>https://pl.aloegames.com/go/${shortUrl.shortCode}</li>-->
            <li>https://ru.aloegames.com/go/${shortUrl.shortCode}</li>
            <!--<li>https://msk.aloegames.com/go/${shortUrl.shortCode}</li>-->
            <li>https://www.aloegames.com/go/${shortUrl.shortCode}</li>
            <li>https://shorturl.aloegames.com/go/${shortUrl.shortCode}</li>
            <li>https://aloegames.chickenkiller.com/go/${shortUrl.shortCode}</li>
            <li>https://aloegames.duckdns.org/go/${shortUrl.shortCode}</li>
            <li>https://g-o.404.mn/${shortUrl.shortCode}</li>
            <li>https://g.kfa.cl/${shortUrl.shortCode}</li>
            <li>https://go.wf.md/${shortUrl.shortCode}</li>
            <li>https://g-o.duckdns.org/${shortUrl.shortCode}</li>
        `;
    } catch (error) {
        console.error(error);
        alert(error.message);
    }
});