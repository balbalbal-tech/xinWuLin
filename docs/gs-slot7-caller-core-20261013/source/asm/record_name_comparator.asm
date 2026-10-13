
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000096921e <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3af33>:
  96921e:	55                   	push   rbp
  96921f:	48 89 e5             	mov    rbp,rsp
  969222:	48 83 ec 20          	sub    rsp,0x20
  969226:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  96922a:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  96922e:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  969232:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  969236:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  96923a:	48 89 d6             	mov    rsi,rdx
  96923d:	48 89 c7             	mov    rdi,rax
  969240:	e8 d3 29 ae ff       	call   44bc18 <strcmp@plt>
  969245:	85 c0                	test   eax,eax
  969247:	0f 9f c0             	setg   al
  96924a:	c9                   	leave
  96924b:	c3                   	ret
