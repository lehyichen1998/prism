export default async function Layout({
	form,
	children,
}: Readonly<{
	form: React.ReactNode;
	children: React.ReactNode;
}>) {
	return (
		<>
			<div className="flex items-center">
				<h1 className="text-lg font-semibold md:text-2xl">Holiday Setup</h1>
			</div>
			<div className="flex flex-1">
				{form}
				{children}
			</div>
		</>
	);
}
