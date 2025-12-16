import {
	SecretsManagerClient,
	GetSecretValueCommand,
} from "@aws-sdk/client-secrets-manager";

const client = new SecretsManagerClient({
	region: "ap-southeast-2",
});
const SECRET_ID = "Blueberry.Prism__Secrets";

let cachedSecrets;

export const getSecrets = async () => {
	if (cachedSecrets) {
		return cachedSecrets;
	}

	try {
		const command = new GetSecretValueCommand({
			SecretId: SECRET_ID,
		});

		const response = await client.send(command);

		if (response.SecretString) {
			cachedSecrets = JSON.parse(response.SecretString);
			return cachedSecrets;
		} else {
			throw new Error("SecretString is missing in the retrieved secret");
		}
	} catch (error) {
		console.error("Error object:", error);
		throw new Error(`Could not retrieve secrets: ${error.message}`);
	}
};
