

var indexs=0;
function ChangeImg() {
	indexs++;
	var oneimg=document.getElementById("content_one_screen");
	var img=oneimg.getElementsByTagName("div");
	var onetitle=document.getElementById("content_one_menu");
	var title=onetitle.getElementsByTagName("td");
	var longly=img.length;
	if(indexs>longly) indexs=1;
	for(var i=0;i<longly;i++){
		img[i].className="one_pic_hide";
		title[i+1].className="";
	}
	title[this.indexs].className="blue";
	img[this.indexs-1].className="one_pic";
}
setInterval(ChangeImg,3000);
