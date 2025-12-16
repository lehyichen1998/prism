import fs from "fs";
import path from "path";

export async function login(
	page,
	baseUrl,
	username,
	password,
	loginButtonIdentifier
) {
	await page.goto(baseUrl);

	await page.waitForSelector(username.usernameIdentifier, { visible: true });
	await page.type(username.usernameIdentifier, username.username);
	await page.type(password.passwordIdentifier, password.password);
	await page.locator(loginButtonIdentifier).click();

	await page.waitForNavigation();
}

export async function downloadFile(
	page,
	downloadButtonSelector,
	downloadPath,
	fileIdentifier
) {
	if (!fs.existsSync(downloadPath)) {
		fs.mkdirSync(downloadPath, { recursive: true });
	}

	const client = await page.createCDPSession();
	await client.send("Page.setDownloadBehavior", {
		behavior: "allow",
		downloadPath: downloadPath,
	});

	await page.click(downloadButtonSelector);

	const findFile = () => {
		const files = fs.readdirSync(downloadPath);
		return files.find((f) => f.includes(fileIdentifier));
	};

	const timeout = Date.now() + 2 * 60 * 1000;

	let downloadedFile = findFile();
	while (
		(!downloadedFile || downloadedFile.endsWith(".crdownload")) &&
		Date.now() < timeout
	) {
		await new Promise((resolve) => setTimeout(resolve, 100));
		downloadedFile = findFile();
	}

	if (!downloadedFile) {
		return null;
	}

	return path.join(downloadPath, downloadedFile);
}
