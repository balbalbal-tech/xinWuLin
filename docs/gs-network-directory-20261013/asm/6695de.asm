
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006695de:
  6695de:	55                   	push   rbp
  6695df:	48 89 e5             	mov    rbp,rsp
  6695e2:	48 83 ec 40          	sub    rsp,0x40
  6695e6:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  6695ea:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  6695ed:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  6695f1:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  6695f4:	48 8b 05 cd 4e 82 01 	mov    rax,QWORD PTR [rip+0x1824ecd]        # 1e8e4c8
  6695fb:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  669602:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  669605:	89 d6                	mov    esi,edx
  669607:	48 89 c7             	mov    rdi,rax
  66960a:	e8 2d b9 e6 ff       	call   4d4f3c
  66960f:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  669613:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  669618:	0f 84 9d 00 00 00    	je     6696bb
  66961e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  669622:	8b 80 14 71 04 00    	mov    eax,DWORD PTR [rax+0x47114]
  669628:	85 c0                	test   eax,eax
  66962a:	0f 84 8b 00 00 00    	je     6696bb
  669630:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  669634:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  669638:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  66963c:	8b 50 01             	mov    edx,DWORD PTR [rax+0x1]
  66963f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  669643:	89 90 18 71 04 00    	mov    DWORD PTR [rax+0x47118],edx
  669649:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  66964d:	8b 50 05             	mov    edx,DWORD PTR [rax+0x5]
  669650:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  669654:	89 90 1c 71 04 00    	mov    DWORD PTR [rax+0x4711c],edx
  66965a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66965e:	8b 90 14 71 04 00    	mov    edx,DWORD PTR [rax+0x47114]
  669664:	48 8b 05 5d 4e 82 01 	mov    rax,QWORD PTR [rip+0x1824e5d]        # 1e8e4c8
  66966b:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  669672:	89 d6                	mov    esi,edx
  669674:	48 89 c7             	mov    rdi,rax
  669677:	e8 04 a8 e8 ff       	call   4f3e80
  66967c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  669680:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  669685:	74 34                	je     6696bb
  669687:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66968b:	8b 90 74 05 00 00    	mov    edx,DWORD PTR [rax+0x574]
  669691:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  669695:	41 b9 01 00 00 00    	mov    r9d,0x1
  66969b:	4c 8d 05 92 1c d4 00 	lea    r8,[rip+0xd41c92]        # 13ab334
  6696a2:	48 8d 0d 8c 1c d4 00 	lea    rcx,[rip+0xd41c8c]        # 13ab335
  6696a9:	48 89 c6             	mov    rsi,rax
  6696ac:	48 8b 05 35 33 82 01 	mov    rax,QWORD PTR [rip+0x1823335]        # 1e8c9e8
  6696b3:	48 89 c7             	mov    rdi,rax
  6696b6:	e8 51 80 e4 ff       	call   4b170c
  6696bb:	c9                   	leave
  6696bc:	c3                   	ret
