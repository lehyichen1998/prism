import { clsx, type ClassValue } from "clsx";
import { twMerge } from "tailwind-merge";

export function cn(...inputs: ClassValue[]) {
	return twMerge(clsx(inputs));
}

export const formatDateToString = (date: Date): string => {
	const year = date.getFullYear();
	const month = String(date.getMonth() + 1).padStart(2, "0");
	const day = String(date.getDate()).padStart(2, "0");

	return `${year}-${month}-${day}`;
};

export function buildFormData(formData: FormData) {
	const object: { [key: string]: any } = {};
	formData.forEach(function (value, key) {
		if (key.includes("[label]")) {
			return;
		}
		if (key.includes("[value]")) {
			const newKey = key.replace("[value]", "");
			object[newKey] = value;
			return;
		}

		object[key] = value;
	});

	return object;
}

export function parseJwt<T>(token: string) {
	return JSON.parse(Buffer.from(token.split(".")[1], "base64").toString());
}