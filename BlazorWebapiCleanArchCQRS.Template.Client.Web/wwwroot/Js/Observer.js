window.Observer = {
    observer: null,

    scrollFirst: function (dotnetHelper, targetId, funcName) {
        window.scroll(0, document.body.scrollHeight);



    },
    init: function (dotnetHelper, targetId, funcName) {
        var f = true;
        this.observer = new IntersectionObserver(e => {
            var entry = e[0];
            if (entry.isIntersecting && f) {
                f = false;
                dotnetHelper.invokeMethodAsync("AfterR");
            }
            else {
                return
            }


        });

        var target = document.getElementById(targetId);
        if (target == null) return;

        this.observer.observe(target);



    }

}