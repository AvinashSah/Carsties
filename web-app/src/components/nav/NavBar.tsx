import {Suspense} from "react";
import {CarFront} from "lucide-react";
import Link from "next/link";
import SearchInput from "@/components/nav/SearchInput";
import LoginButton from "@/components/nav/LoginButton";

export default function NavBar() {
    return (
        <header className={'sticky top-0 z-50 p-3 bg-background items-center shadow-lg flex justify-between'}>
            <Link href='/' className='flex items-center gap-2 text-3xl font-semibold text-red-500'>
                <CarFront size={50}/>
                <div>Auction</div>
            </Link>
            <Suspense fallback={<div className="w-1/2 h-10 rounded-full bg-muted animate-pulse"/>}>
                <SearchInput/>
            </Suspense>
            <LoginButton/>
        </header>
    );
}