import fs from "fs";
import { parse } from "csv-parse/sync";

export async function readCsv(filePath) {
	try {
		await fs.promises.access(filePath);

		const fileContent = await fs.promises.readFile(filePath, "utf-8");

		const records = parse(fileContent, {
			columns: true,
			skip_empty_lines: true,
			trim: true,
		});

		await fs.promises.unlink(filePath);
		return records;
	} catch (error) {
		if (error.code === "ENOENT") {
			return null;
		}

		throw error;
	}
}
