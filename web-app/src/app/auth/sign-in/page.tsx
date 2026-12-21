import {Suspense} from "react";
import {Lock, Search} from "lucide-react";
import {Card} from "@/components/ui/card";
import LoginButton from "@/components/nav/LoginButton";

export default function SignInPage(props: PageProps<"/auth/sign-in">) {
    return (
        <Card className='h-100 w-1/2 mx-auto my-auto flex flex-col gap-3 justify-center items-center text-center'>
            <Lock className='h-28 w-28'/>
            <h2 className='text-2xl font-semibold'>You need to sign in to do that</h2>
            <p className='text-muted-foreground text-center'>
                Please click the login button below to continue
            </p>
            {/* searchParams are request data, so the button streams in after the card */}
            <Suspense fallback={<div className='h-10 w-24 rounded-md bg-muted animate-pulse'/>}>
                <SignInButton searchParams={props.searchParams}/>
            </Suspense>
        </Card>
    );
}

async function SignInButton({searchParams}: Pick<PageProps<"/auth/sign-in">, 'searchParams'>) {
    const params = await searchParams;
    const callback = String(params["callbackUrl"]) || "/";

    return <LoginButton callbackUrl={callback}/>;
}
