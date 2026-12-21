import {Suspense} from "react";
import {getCurrentUser} from "@/lib/auth";
import {Card, CardContent, CardFooter, CardHeader} from "@/components/ui/card";
import {Button} from "@/components/ui/button";
import AuthTestButton from "./AuthTestButton";

export default function Page() {
    return (
        <Card>
            <CardHeader className='text-2xl font-semibold border-b'>
                User Session data
            </CardHeader>
            <CardContent className='min-h-40 p-4'>
                {/* reading the session needs request headers, so it streams in after the card */}
                <Suspense fallback={<div className='text-muted-foreground'>Loading session...</div>}>
                    <SessionDetails/>
                </Suspense>
            </CardContent>
            <CardFooter className='flex flex-col items-start'>
                <h2 className='text-xl font-semibold items-start'>
                    Test API Call
                </h2>
                <div className='mt-3'>
                    <AuthTestButton/>
                </div>
            </CardFooter>
        </Card>

    );
}

async function SessionDetails() {
    const user = await getCurrentUser();

    return user ? (<pre>{JSON.stringify(user, null, 2)}</pre>) :
        (<div>User nor signed in</div>);
}
