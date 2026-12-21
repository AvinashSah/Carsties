import {Suspense} from "react";
import {CarFront} from "lucide-react";
import Link from "next/link";
import SearchInput from "@/components/nav/SearchInput";
import LoginButton from "@/components/nav/LoginButton";
import {getCurrentUser} from "@/lib/auth";
import {UserMenu} from "@/components/nav/UserMenu";
import {buttonVariants} from "@/components/ui/button";

export default function NavBar() {
    return (
        <header className={'sticky top-0 z-50 p-3 bg-background items-center shadow-lg flex justify-between'}>
            <Link href='/' className='flex items-center gap-2 text-3xl font-semibold text-red-500'>
                <CarFront size={50}/>
                <div>Car Auctions</div>
            </Link>
            <Suspense fallback={<div className="w-1/2 h-10 rounded-full bg-muted animate-pulse"/>}>
                <SearchInput/>
            </Suspense>
            {/* reading the session needs request headers, so it streams in after the static header */}
            <Suspense fallback={<div className="w-40 h-10 rounded-md bg-muted animate-pulse"/>}>
                <UserSection/>
            </Suspense>
        </header>
    );
}

async function UserSection() {
    const user = await getCurrentUser();

    return (
        <>
            {user ? (<UserMenu user={user}/>
            ) : (
                <div className='flex items-center gap-2'>
                    <LoginButton/>
                    <Link className={buttonVariants({variant: 'default', size: 'lg'})}
                          href={`${process.env.NEXT_PUBLIC_ID_URL}/Account/Register`}>
                        Register
                    </Link>
                </div>
            )}
        </>
    );
}