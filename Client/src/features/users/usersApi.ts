import { createApi } from '@reduxjs/toolkit/query/react';
import { retry } from '@reduxjs/toolkit/query/react';
import { baseQueryWithReauth } from "../auth/baseQueryWithReauth";

interface UserProfile {
    firstName: string;
    lastName: string;
    isActive: boolean;
    fullName: string;
    id: string;
    userName: string;
    email: string;
    phoneNumber: string | null;
    emailConfirmed: boolean;
    createdBy: string | null;
    createdDate: string;
    updatedBy: string | null;
    updatedDate: string;
    isDeleted: boolean;
    deletedBy: string | null;
    deletedDate: string | null;
}

interface ChangePasswordRequest {
    currentPassword: string;
    newPassword: string;
    confirmNewPassword: string;
}

interface UpdateEmailRequest {
    newEmail: string;
    currentPassword: string;
}

export const usersApi = createApi({
    reducerPath: 'usersApi',
    baseQuery: retry(baseQueryWithReauth, {
        maxRetries: 3,
        backoff: async (attempt) => {
            const delay = Math.min(1000 * Math.pow(2, attempt), 30000);
            await new Promise(resolve => setTimeout(resolve, delay));
        },
    }),
    tagTypes: ['UserProfile'],
    endpoints: (builder) => ({
        getUserProfile: builder.query<UserProfile, string>({
            query: (userId) => `users/${userId}`,
            providesTags: ['UserProfile']
        }),

        changePassword: builder.mutation<void, { userId: string; request: ChangePasswordRequest }>({
            query: ({ userId, request }) => ({
                url: `users/${userId}/change-password`,
                method: 'POST',
                body: request
            })
        }),

        updateEmail: builder.mutation<void, { userId: string; request: UpdateEmailRequest }>({
            query: ({ userId, request }) => ({
                url: `users/${userId}/update-email`,
                method: 'POST',
                body: request
            }),
            invalidatesTags: ['UserProfile']
        })
    })
});

export const {
    useGetUserProfileQuery,
    useChangePasswordMutation,
    useUpdateEmailMutation
} = usersApi;
