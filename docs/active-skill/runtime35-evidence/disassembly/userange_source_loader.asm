
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000006a62ac <_ZN10KMissleSetD1Ev@@Base+0x10fba>:
  6a62ac:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a62b2:	48 63 d0             	movsxd rdx,eax
  6a62b5:	48 89 d0             	mov    rax,rdx
  6a62b8:	48 c1 e0 02          	shl    rax,0x2
  6a62bc:	48 01 d0             	add    rax,rdx
  6a62bf:	48 01 c0             	add    rax,rax
  6a62c2:	48 01 d0             	add    rax,rdx
  6a62c5:	48 c1 e0 05          	shl    rax,0x5
  6a62c9:	48 05 9c 00 00 00    	add    rax,0x9c
  6a62cf:	48 03 85 38 fc ff ff 	add    rax,QWORD PTR [rbp-0x3c8]
  6a62d6:	48 8d 50 08          	lea    rdx,[rax+0x8]
  6a62da:	8b b5 28 fc ff ff    	mov    esi,DWORD PTR [rbp-0x3d8]
  6a62e0:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a62e7:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a62ed:	49 89 d0             	mov    r8,rdx
  6a62f0:	b9 00 00 00 00       	mov    ecx,0x0
  6a62f5:	48 8d 15 40 e0 d0 00 	lea    rdx,[rip+0xd0e040]        # 13b433c <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x50e3c>
  6a62fc:	48 89 c7             	mov    rdi,rax
  6a62ff:	ff d3                	call   rbx
