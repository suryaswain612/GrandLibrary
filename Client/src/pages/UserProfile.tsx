import React, { useState } from 'react';
import { useSelector } from 'react-redux';
import { useGetUserProfileQuery, useChangePasswordMutation, useUpdateEmailMutation } from '@/features/users/usersApi';
import { selectCurrentUser } from '@/features/auth/authSlice';
import LoadingSpinner from '@/components/common/LoadingSpinner';
import { toast } from 'react-hot-toast';

export default function UserProfile() {
    const user = useSelector(selectCurrentUser);
    const { data: profile, isLoading } = useGetUserProfileQuery(user?.id!);
    const [changePassword] = useChangePasswordMutation();
    const [updateEmail] = useUpdateEmailMutation();

    const [isChangingPassword, setIsChangingPassword] = useState(false);
    const [isChangingEmail, setIsChangingEmail] = useState(false);
    const [passwordForm, setPasswordForm] = useState({
        currentPassword: '',
        newPassword: '',
        confirmNewPassword: ''
    });
    const [emailForm, setEmailForm] = useState({
        newEmail: '',
        currentPassword: ''
    });

    const handlePasswordChange = async (e: React.FormEvent) => {
        e.preventDefault();
        if (passwordForm.newPassword !== passwordForm.confirmNewPassword) {
            toast.error('New passwords do not match');
            return;
        }

        try {
            await changePassword({
                userId: user!.id,
                request: passwordForm
            }).unwrap();
            toast.success('Password updated successfully');
            setIsChangingPassword(false);
            setPasswordForm({
                currentPassword: '',
                newPassword: '',
                confirmNewPassword: ''
            });
        } catch (error) {
            toast.error('Failed to update password');
        }
    };

    const handleEmailChange = async (e: React.FormEvent) => {
        e.preventDefault();
        try {
            await updateEmail({
                userId: user!.id,
                request: emailForm
            }).unwrap();
            toast.success('Email updated successfully');
            setIsChangingEmail(false);
            setEmailForm({
                newEmail: '',
                currentPassword: ''
            });
        } catch (error) {
            toast.error('Failed to update email');
        }
    };

    if (isLoading || !profile) {
        return (
            <div className="flex justify-center items-center min-h-screen">
                <LoadingSpinner />
            </div>
        );
    }

    return (
        <div className="max-w-4xl mx-auto px-4 py-8">
            <h1 className="text-3xl font-serif font-bold text-library-text-primary dark:text-library-dark-text-primary mb-8">
                Profile
            </h1>

            <div className="bg-white dark:bg-library-dark-paper rounded-lg shadow-md p-6 mb-8">
                <div className="grid grid-cols-2 gap-6">
                    <div>
                        <h2 className="text-xl font-medium mb-4">Personal Information</h2>
                        <div className="space-y-4">
                            <div>
                                <label className="block text-sm font-medium text-gray-700 dark:text-gray-300">Full Name</label>
                                <p className="mt-1 text-gray-900 dark:text-gray-100">{profile.fullName}</p>
                            </div>
                            <div>
                                <label className="block text-sm font-medium text-gray-700 dark:text-gray-300">Email</label>
                                <p className="mt-1 text-gray-900 dark:text-gray-100">{profile.email}</p>
                            </div>
                            <div>
                                <label className="block text-sm font-medium text-gray-700 dark:text-gray-300">Username</label>
                                <p className="mt-1 text-gray-900 dark:text-gray-100">{profile.userName}</p>
                            </div>
                        </div>
                    </div>

                    <div>
                        <h2 className="text-xl font-medium mb-4">Account Settings</h2>
                        <div className="space-y-4">
                            <button
                                onClick={() => setIsChangingPassword(!isChangingPassword)}
                                className="text-library-primary dark:text-library-dark-primary hover:underline"
                            >
                                Change Password
                            </button>
                            <button
                                onClick={() => setIsChangingEmail(!isChangingEmail)}
                                className="block text-library-primary dark:text-library-dark-primary hover:underline"
                            >
                                Change Email
                            </button>
                        </div>
                    </div>
                </div>
            </div>

            {isChangingPassword && (
                <div className="bg-white dark:bg-library-dark-paper rounded-lg shadow-md p-6 mb-8">
                    <h2 className="text-xl font-medium mb-4">Change Password</h2>
                    <form onSubmit={handlePasswordChange} className="space-y-4">
                        <div>
                            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300">
                                Current Password
                            </label>
                            <input
                                type="password"
                                value={passwordForm.currentPassword}
                                onChange={(e) => setPasswordForm({ ...passwordForm, currentPassword: e.target.value })}
                                className="mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-library-primary focus:ring-library-primary dark:bg-gray-800 dark:border-gray-700"
                                required
                            />
                        </div>
                        <div>
                            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300">
                                New Password
                            </label>
                            <input
                                type="password"
                                value={passwordForm.newPassword}
                                onChange={(e) => setPasswordForm({ ...passwordForm, newPassword: e.target.value })}
                                className="mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-library-primary focus:ring-library-primary dark:bg-gray-800 dark:border-gray-700"
                                required
                            />
                        </div>
                        <div>
                            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300">
                                Confirm New Password
                            </label>
                            <input
                                type="password"
                                value={passwordForm.confirmNewPassword}
                                onChange={(e) => setPasswordForm({ ...passwordForm, confirmNewPassword: e.target.value })}
                                className="mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-library-primary focus:ring-library-primary dark:bg-gray-800 dark:border-gray-700"
                                required
                            />
                        </div>
                        <div className="flex justify-end space-x-4">
                            <button
                                type="button"
                                onClick={() => setIsChangingPassword(false)}
                                className="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-md hover:bg-gray-50 dark:bg-gray-800 dark:text-gray-300 dark:border-gray-600 dark:hover:bg-gray-700"
                            >
                                Cancel
                            </button>
                            <button
                                type="submit"
                                className="px-4 py-2 text-sm font-medium text-white bg-library-primary border border-transparent rounded-md hover:bg-library-primary/90 dark:bg-library-dark-primary dark:hover:bg-library-dark-primary/90"
                            >
                                Update Password
                            </button>
                        </div>
                    </form>
                </div>
            )}

            {isChangingEmail && (
                <div className="bg-white dark:bg-library-dark-paper rounded-lg shadow-md p-6">
                    <h2 className="text-xl font-medium mb-4">Change Email</h2>
                    <form onSubmit={handleEmailChange} className="space-y-4">
                        <div>
                            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300">
                                New Email
                            </label>
                            <input
                                type="email"
                                value={emailForm.newEmail}
                                onChange={(e) => setEmailForm({ ...emailForm, newEmail: e.target.value })}
                                className="mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-library-primary focus:ring-library-primary dark:bg-gray-800 dark:border-gray-700"
                                required
                            />
                        </div>
                        <div>
                            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300">
                                Current Password
                            </label>
                            <input
                                type="password"
                                value={emailForm.currentPassword}
                                onChange={(e) => setEmailForm({ ...emailForm, currentPassword: e.target.value })}
                                className="mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-library-primary focus:ring-library-primary dark:bg-gray-800 dark:border-gray-700"
                                required
                            />
                        </div>
                        <div className="flex justify-end space-x-4">
                            <button
                                type="button"
                                onClick={() => setIsChangingEmail(false)}
                                className="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-md hover:bg-gray-50 dark:bg-gray-800 dark:text-gray-300 dark:border-gray-600 dark:hover:bg-gray-700"
                            >
                                Cancel
                            </button>
                            <button
                                type="submit"
                                className="px-4 py-2 text-sm font-medium text-white bg-library-primary border border-transparent rounded-md hover:bg-library-primary/90 dark:bg-library-dark-primary dark:hover:bg-library-dark-primary/90"
                            >
                                Update Email
                            </button>
                        </div>
                    </form>
                </div>
            )}
        </div>
    );
}
