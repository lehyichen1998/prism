import { ISamReportingAdapter } from "../adapters/isamAdapter.mjs";
import { LmaxReportingAdapter } from "../adapters/lmaxAdapter.mjs";
import { getSecrets } from "./secretsManagerService.mjs";

export async function getAdapter(provider) {
	const secrets = await getSecrets();
	switch (provider.toUpperCase()) {
		case "LMAX":
			return new LmaxReportingAdapter(secrets);
		case "ISAM":
			return new ISamReportingAdapter(secrets);
		default:
			throw new Error(`Unsupported provider: ${provider}`);
	}
}
