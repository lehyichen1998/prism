export default async function Layout({
	children,
	eod,
}: Readonly<{
	children: React.ReactNode;
	eod: React.ReactNode;
}>) {
	return (
		<>
			<div className="flex items-center">
				<h1 className="text-lg font-semibold md:text-2xl">Reports</h1>
			</div>
			<div className="w-full">
				{children}
				{eod}
			</div>
		</>
	);
}
