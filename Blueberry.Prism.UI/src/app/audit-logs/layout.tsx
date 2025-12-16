export default async function Layout({
	children,
}: Readonly<{
	children: React.ReactNode;
}>) {
	return (
		<>
			<div className="flex items-center">
				<h1 className="text-lg font-semibold md:text-2xl">Audit Logs</h1>
			</div>
			<div className="w-full overflow-y-auto">{children}</div>
		</>
	);
}
