
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005b1176:
  5b1176:	ff 00                	incl   (%rax)
  5b1178:	0f 95 c0             	setne  %al
  5b117b:	84 c0                	test   %al,%al
  5b117d:	0f 84 ce 00 00 00    	je     5b1251
  5b1183:	48 8b 85 88 fb ff ff 	mov    -0x478(%rbp),%rax
  5b118a:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5b1190:	be 01 00 00 00       	mov    $0x1,%esi
  5b1195:	48 89 c7             	mov    %rax,%rdi
  5b1198:	e8 9d 36 f2 ff       	call   4d483a
  5b119d:	3d 10 27 00 00       	cmp    $0x2710,%eax
  5b11a2:	0f 9f c0             	setg   %al
  5b11a5:	84 c0                	test   %al,%al
  5b11a7:	74 40                	je     5b11e9
  5b11a9:	48 8b 85 88 fb ff ff 	mov    -0x478(%rbp),%rax
  5b11b0:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5b11b6:	be 01 00 00 00       	mov    $0x1,%esi
  5b11bb:	48 89 c7             	mov    %rax,%rdi
  5b11be:	e8 77 36 f2 ff       	call   4d483a
  5b11c3:	89 c1                	mov    %eax,%ecx
  5b11c5:	ba 1f 85 eb 51       	mov    $0x51eb851f,%edx
  5b11ca:	89 c8                	mov    %ecx,%eax
  5b11cc:	f7 ea                	imul   %edx
  5b11ce:	c1 fa 05             	sar    $0x5,%edx
  5b11d1:	89 c8                	mov    %ecx,%eax
  5b11d3:	c1 f8 1f             	sar    $0x1f,%eax
  5b11d6:	29 c2                	sub    %eax,%edx
  5b11d8:	8b 85 1c fe ff ff    	mov    -0x1e4(%rbp),%eax
  5b11de:	0f af c2             	imul   %edx,%eax
  5b11e1:	89 85 1c fe ff ff    	mov    %eax,-0x1e4(%rbp)
  5b11e7:	eb 40                	jmp    5b1229
  5b11e9:	48 8b 85 88 fb ff ff 	mov    -0x478(%rbp),%rax
  5b11f0:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5b11f6:	be 01 00 00 00       	mov    $0x1,%esi
  5b11fb:	48 89 c7             	mov    %rax,%rdi
  5b11fe:	e8 37 36 f2 ff       	call   4d483a
  5b1203:	89 c1                	mov    %eax,%ecx
  5b1205:	0f af 8d 1c fe ff ff 	imul   -0x1e4(%rbp),%ecx
  5b120c:	ba 1f 85 eb 51       	mov    $0x51eb851f,%edx
  5b1211:	89 c8                	mov    %ecx,%eax
  5b1213:	f7 ea                	imul   %edx
  5b1215:	c1 fa 05             	sar    $0x5,%edx
  5b1218:	89 c8                	mov    %ecx,%eax
  5b121a:	c1 f8 1f             	sar    $0x1f,%eax
  5b121d:	89 d1                	mov    %edx,%ecx
  5b121f:	29 c1                	sub    %eax,%ecx
  5b1221:	89 c8                	mov    %ecx,%eax
  5b1223:	89 85 1c fe ff ff    	mov    %eax,-0x1e4(%rbp)
  5b1229:	48 8b 85 88 fb ff ff 	mov    -0x478(%rbp),%rax
  5b1230:	48 8d 98 c0 01 00 00 	lea    0x1c0(%rax),%rbx
  5b1237:	8b 85 1c fe ff ff    	mov    -0x1e4(%rbp),%eax
  5b123d:	b9 01 00 00 00       	mov    $0x1,%ecx
  5b1242:	89 c2                	mov    %eax,%edx
  5b1244:	be 02 00 00 00       	mov    $0x2,%esi
  5b1249:	48                   	rex.W
