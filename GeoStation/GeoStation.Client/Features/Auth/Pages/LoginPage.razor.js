window.handleGoogleCredentialResponse = (response) => {
    if (window.blazorLoginHelper) {
        window.blazorLoginHelper.invokeMethodAsync('OnGoogleLoginSuccess', response.credential);
    }
};

export function init(dotNetHelper) {
    window.blazorLoginHelper = dotNetHelper;
}

