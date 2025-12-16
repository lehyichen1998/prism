export default async function Layout({
	children,
}: Readonly<{
	children: React.ReactNode;
}>) {
	return (
		<>
			<div className="flex items-center">
				<h1 className="text-lg font-semibold md:text-lg">Symbol Multipliers</h1>
			</div>
			<div className="mt-4 w-full">{children}</div>
		</>
	);
}
