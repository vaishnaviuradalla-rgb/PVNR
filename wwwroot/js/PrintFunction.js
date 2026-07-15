function PrintThisPage() {
    var sOption = "toolbar=yes,location=no,directories=yes,menubar=yes,";
    sOption += "scrollbars=yes,left=100,top=25";
    var sWinHTML = document.getElementById('PrintContent').innerHTML;
    var sHeadingHTML = '';
    if (document.getElementById('headingContent') != null) {
        sHeadingHTML = document.getElementById('headingContent').innerHTML;
    }
    var winprint = window.open("", "", sOption);
    winprint.document.open();
    winprint.document.write('<html><LINK href=css/style.css rel=Stylesheet><body>');
    winprint.document.write('<table align=center>');
    if (sHeadingHTML != '') {
        winprint.document.write('<tr><td>' + sHeadingHTML + '</td></tr>');
    }
    winprint.document.write('<tr><td>' + sWinHTML + '</td></tr>');
    winprint.document.write('</table>');
    winprint.document.write('</body></html>');
    winprint.document.close();
    winprint.focus();
    winprint.print();
    winprint.close();
}
function PrintThisPageWithCount(from) {
    var newWindow = window.open("./print.asp?from=" + from, "printWindow", "width=10, height=10");
    newWindow.close();
    PrintThisPage();
}