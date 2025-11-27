
function doPrint() {
    bdhtml = window.document.body.innerHTML;
    sprnstr = "<!--startprint-->";
    eprnstr = "<!--endprint-->";
    prnhtml = bdhtml.substr(bdhtml.indexOf(sprnstr) + 17);
    prnhtml = prnhtml.substring(0, prnhtml.indexOf(eprnstr));
    window.document.body.innerHTML = prnhtml;
    var obj = window.document.body;
    doZoom(obj, 18); //放大打印
    window.print();
}
function doZoom(artibody, size) {
    if (!artibody) {
        return;
    }
    setChildNodesByCurrentNode(artibody, size);
}
function setChildNodesByCurrentNode(node, size) {
    for (var i = 0; i < node.childNodes.length; i++) {
        var artibodyChild = node.childNodes[i];
        if (artibodyChild.nodeType == 1) {
            artibodyChild.className = "";
            artibodyChild.style.fontSize = size + 'px';
            artibodyChild.style.fontFamily = '仿宋_GB2312,宋体,"Times New Roman",Georgia,serif';
            artibodyChild.style.fontWeight = 900;
            if (artibodyChild.childNodes.length > 0) {
                setChildNodesByCurrentNode(artibodyChild, size);
            }
        }
    }
}