'use client'

import {FieldGroup, FieldSet} from "@/components/ui/field";
import {Button} from "@/components/ui/button";
import {FieldValues, useForm} from "react-hook-form";
import {useRouter} from "next/navigation";
import {useEffect, useState, useTransition} from "react";
import AppTextInput from "@/components/ui/app-text-input";
import {createListing} from "@/features/listings/actions";

export default function AuctionForm() {
    const {control, handleSubmit, setFocus, formState: {isSubmitting}} = useForm();
    const router = useRouter();
    const [isPending, startTransition] = useTransition();
    // set after mount: reading the clock during render blocks Next.js prerendering
    const [minDate, setMinDate] = useState<Date>();

    useEffect(() => {
        setFocus('make')
        startTransition(() => setMinDate(new Date()));
    }, [setFocus])

    const onSubmit = (data: FieldValues) => {
        startTransition(async () => {
            const result = await createListing({
                ...data,
                reservePrice: data.reservePrice || 0,
                auctionEnd: new Date(data.auctionEnd).toISOString(),
            });
            
            if(!result.ok) {
                console.log("error", result.error)
            }else {
                router.push(`/listings/${result.data.id}`);
            }
            
        })
    }

    return (
        <form onSubmit={handleSubmit(onSubmit)}>
            <FieldSet className='w-full'>
                <FieldGroup>
                    <div className='grid grid-cols-2 gap-4'>
                        <AppTextInput
                            name='make'
                            label='Make'
                            control={control}
                            placeholder='Car manufacturer'
                            rules={{required: 'Car Manufacturer name is required'}}
                        />
                        <AppTextInput
                            name='model'
                            label='Model'
                            control={control}
                            placeholder='Car Model'
                            rules={{required: 'Car Model name is required'}}
                        />
                    </div>
                    <div className='grid grid-cols-2 gap-4'>
                        <AppTextInput
                            name='color'
                            label='Color'
                            control={control}
                            placeholder='Color of the Car'
                            rules={{required: 'Car Color is required'}}
                        />
                        <AppTextInput
                            name='year'
                            label='Year of Car Manufacture'
                            control={control}
                            type='number'
                            placeholder='When was you car manufactured'
                            rules={{required: 'Car Manufactured Year is required'}}
                        />
                    </div>
                    <div className='grid grid-cols-2 gap-4'>
                        <AppTextInput
                            name='mileage'
                            label='How many miles on the clock'
                            control={control}
                            type={'number'}
                            placeholder='Odometer reading of the Car'
                            rules={{required: 'Odometer reading is required'}}
                        />
                        <AppTextInput
                            name='auctionEnd'
                            label='When do you want the Auction to end ?'
                            control={control}
                            type='datetime-local'
                            minDate={minDate}
                            rules={{
                                required: 'Auction end date time is required',
                                validate: value =>
                                    new Date(value) > new Date() || 'Auction end Date can only be in future'
                            }}
                        />
                    </div>
                    <div className='grid grid-cols-2 gap-4'>
                        <AppTextInput
                            name='reservePrice'
                            label='Do you want a reserve price of your car?'
                            control={control}
                            type='number'
                            placeholder='0'
                        />
                        <AppTextInput
                            name='imageUrl'
                            label='Image URL of the car'
                            control={control}
                            placeholder='http://image.com'
                            rules={{required: 'Image URL is required'}}
                        />
                    </div>
                    <AppTextInput
                        name='description'
                        label='Description'
                        control={control}
                        rows={4}
                        multiline={true}
                        placeholder='Little details you want to share about your car'
                        rules={{
                            required: 'Description is required',
                            minLength: {value: 20, message: 'Description must be atleast 20 characters'}
                        }}
                    />

                </FieldGroup>
            </FieldSet>
            <div className='flex justify-end gap-3 mt-4'>
                <Button variant='secondary' type='reset'>Reset</Button>
                <Button variant='destructive' onClick={() => router.back()}>Cancel</Button>
                <Button
                    variant='default'
                    type='submit'
                    disabled={isSubmitting || isPending}
                >
                    {isPending ? 'Submitting...' : 'Submit'}
                </Button>
            </div>
        </form>
    );
}